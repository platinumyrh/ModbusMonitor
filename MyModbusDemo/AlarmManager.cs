using System.Collections.Concurrent;
using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 报警判定：只在“正常↔报警”状态切换时产生记录，避免每个采集周期都记一条
    public static class AlarmManager
    {
        private const int QueueCapacity = 2000;
        private const int MaxRetry = 3;

        private static readonly object syncRoot = new object();
        private static readonly Dictionary<DevicePoint, AlarmRecord> activeMap = new Dictionary<DevicePoint, AlarmRecord>();

        // 待写库的操作：true = 新报警插入，false = 已有报警补结束时间
        private static readonly BlockingCollection<(AlarmRecord Record, bool IsInsert)> queue = new BlockingCollection<(AlarmRecord, bool)>(QueueCapacity);

        private static readonly Task consumer;

        private static int droppedCount;

        // 队列满、或者写库重试后仍失败时被丢掉的条数
        public static int DroppedCount
        {
            get { return Interlocked.CompareExchange(ref droppedCount, 0, 0); }
        }

        // 最近一次写库失败的原因，成功后清空
        public static string LastDbError { get; private set; } = "";

        static AlarmManager()
        {
            // 这个循环大部分时间在等队列，用独立线程，不占线程池
            consumer = Task.Factory.StartNew(Consume, TaskCreationOptions.LongRunning);

            // 上次运行留下的活动报警不会再有采集线程来解除，这里先收尾
            try
            {
                int orphans = AlarmService.CloseOrphans();
                if (orphans > 0)
                {
                    LogManager.Write(LogType.Alarm, "", "上次运行遗留 " + orphans + " 条活动报警，已按结束处理");
                }
            }
            catch (Exception ex)
            {
                LastDbError = ex.InnerException?.Message ?? ex.Message;
            }
        }

        // 当前活动报警，界面表格直接展示这份
        public static List<AlarmRecord> ActiveAlarms { get; } = new List<AlarmRecord>();

        // 已经恢复的历史记录，后面入库直接从这里取
        public static List<AlarmRecord> History { get; } = new List<AlarmRecord>();

        private static int version;

        // 采集线程改动列表时版本号 +1，界面据此决定要不要重画表格
        public static int Version
        {
            get
            {
                lock (syncRoot)
                {
                    return version;
                }
            }
        }

        public static List<AlarmRecord> GetActiveAlarms()
        {
            lock (syncRoot)
            {
                return new List<AlarmRecord>(ActiveAlarms);
            }
        }

        // 断开连接时调用：采集已停，活动报警等不到恢复，直接按结束处理
        public static void ClearActive()
        {
            lock (syncRoot)
            {
                if (ActiveAlarms.Count == 0) return;

                DateTime now = DateTime.Now;
                foreach (AlarmRecord record in ActiveAlarms)
                {
                    record.EndTime = now;
                    record.IsActive = false;
                    History.Add(record);

                    Enqueue(record, false);

                    LogManager.Write(LogType.Alarm, record.DeviceName, record.PointName + " 报警因断开连接结束");
                }

                ActiveAlarms.Clear();
                activeMap.Clear();
                version++;
            }
        }

        // 一台设备采集完成后调用，逐点比较当前值和阈值
        public static void Check(Device device)
        {
            foreach (DevicePoint point in device.Points)
            {
                if (!device.LatestValues.TryGetValue(point, out float value)) continue;

                AlarmType? alarmType = GetAlarmType(point, value);

                lock (syncRoot)
                {
                    bool active = activeMap.TryGetValue(point, out AlarmRecord? old);

                    // 报警类型变了（含恢复正常），先把旧记录关掉
                    if (active && old!.Type != alarmType)
                    {
                        old.EndTime = DateTime.Now;
                        old.IsActive = false;
                        activeMap.Remove(point);
                        ActiveAlarms.Remove(old);
                        History.Add(old);
                        version++;
                        active = false;

                        Enqueue(old, false);

                        LogManager.Write(LogType.Alarm, device.Name,
                            point.Name + " 报警已解除（当前 " + Text(value) + point.Unit + "）");
                    }

                    // 从正常进入报警，才产生一条新记录
                    if (alarmType != null && !active)
                    {
                        AlarmRecord record = new AlarmRecord
                        {
                            PointId = point.Id,
                            DeviceName = device.Name,
                            PointName = point.Name,
                            Type = alarmType.Value,
                            TriggerValue = value,
                            LimitValue = alarmType == AlarmType.High ? point.HighLimit!.Value : point.LowLimit!.Value,
                            StartTime = DateTime.Now,
                            IsActive = true
                        };

                        activeMap[point] = record;
                        ActiveAlarms.Add(record);
                        version++;

                        Enqueue(record, true);

                        LogManager.Write(LogType.Alarm, device.Name,
                            point.Name + " " + Text(value) + point.Unit
                            + (alarmType == AlarmType.High ? " 超过上限 " : " 低于下限 ")
                            + Text(record.LimitValue) + point.Unit);
                    }
                }
            }
        }

        private static AlarmType? GetAlarmType(DevicePoint point, float value)
        {
            if (point.HighLimit != null && value > point.HighLimit)
            {
                return AlarmType.High;
            }

            if (point.LowLimit != null && value < point.LowLimit)
            {
                return AlarmType.Low;
            }

            return null;
        }

        private static string Text(float value)
        {
            return value.ToString("0.##");
        }

        // ==================== 写库 ====================

        // 记一条待写库的操作：只入队，不碰数据库
        private static void Enqueue(AlarmRecord record, bool isInsert)
        {
            if (queue.IsAddingCompleted) return;

            // 队列满说明数据库一直写不进去：宁可丢记录，也不能把采集线程堵在这里
            if (!queue.TryAdd((record, isInsert)))
            {
                Interlocked.Increment(ref droppedCount);
            }
        }

        // 程序退出前调用：不再接收新记录，把队列里剩下的写完
        public static void Flush()
        {
            queue.CompleteAdding();
            consumer.Wait(5000);
        }

        private static void Consume()
        {
            // 队列空时这里会挂起，不占 CPU；CompleteAdding 之后循环自然结束
            foreach ((AlarmRecord record, bool isInsert) in queue.GetConsumingEnumerable())
            {
                Save(record, isInsert);
            }
        }

        private static void Save(AlarmRecord record, bool isInsert)
        {
            for (int attempt = 1; attempt <= MaxRetry; attempt++)
            {
                try
                {
                    if (isInsert)
                    {
                        AlarmService.Insert(record);
                    }
                    else
                    {
                        AlarmService.Close(record);
                    }

                    LastDbError = "";
                    return;
                }
                catch (Exception ex)
                {
                    // 写库失败不能抛回采集线程；重试几次还不行就丢掉并计数
                    // 外层是 EF 的套话，真正的原因在 InnerException 里
                    LastDbError = ex.InnerException?.Message ?? ex.Message;

                    if (attempt == MaxRetry)
                    {
                        Interlocked.Increment(ref droppedCount);
                        return;
                    }

                    Thread.Sleep(1000);
                }
            }
        }
    }
}
