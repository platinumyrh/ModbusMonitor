using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 报警判定：只在“正常↔报警”状态切换时产生记录，避免每个采集周期都记一条
    public static class AlarmManager
    {
        private const int QueueCapacity = 2000;

        private static readonly object syncRoot = new object();

        // 当前活动报警，按点位索引；界面要读就走 GetActiveAlarms 拿快照
        private static readonly Dictionary<DevicePoint, AlarmRecord> activeMap = new Dictionary<DevicePoint, AlarmRecord>();

        // 待写库的操作：true = 新报警插入，false = 已有报警补结束时间；逐条写，不凑批
        private static readonly DbWriter<(AlarmRecord Record, bool IsInsert)> writer =
            new DbWriter<(AlarmRecord Record, bool IsInsert)>(QueueCapacity, 1, SaveOne);

        // 队列满、或者写库重试后仍失败时被丢掉的条数
        public static int DroppedCount
        {
            get { return writer.DroppedCount; }
        }

        // 最近一次写库失败的原因，成功后清空
        public static string LastDbError
        {
            get { return writer.LastError; }
        }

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

        // 界面拿一份快照，遍历时不会被采集线程改动
        public static List<AlarmRecord> GetActiveAlarms()
        {
            lock (syncRoot)
            {
                return new List<AlarmRecord>(activeMap.Values);
            }
        }

        // 断开连接时调用：采集已停，活动报警等不到恢复，直接按结束处理
        public static void ClearActive()
        {
            lock (syncRoot)
            {
                if (activeMap.Count == 0) return;

                // CloseRecord 不动集合，这里可以边遍历边关
                foreach (AlarmRecord record in activeMap.Values)
                {
                    CloseRecord(record, record.PointName + " 报警因断开连接结束");
                }

                activeMap.Clear();
                version++;
            }
        }

        // 停用某台设备时调用：只结束这台设备的活动报警
        public static void ClearActive(Device device)
        {
            lock (syncRoot)
            {
                foreach (DevicePoint point in device.PointSnapshot())
                {
                    if (!activeMap.TryGetValue(point, out AlarmRecord? record)) continue;

                    activeMap.Remove(point);
                    version++;

                    CloseRecord(record, point.Name + " 报警因设备停用结束");
                }
            }
        }

        // 停用某个点位时调用：结束它的活动报警
        public static void ClearActive(DevicePoint point)
        {
            lock (syncRoot)
            {
                if (!activeMap.TryGetValue(point, out AlarmRecord? record)) return;

                activeMap.Remove(point);
                version++;

                CloseRecord(record, point.Name + " 报警因点位停用结束");
            }
        }

        // 一台设备采集完成后调用，逐点比较当前值和阈值
        public static void Check(Device device)
        {
            foreach (DevicePoint point in device.PointSnapshot())
            {
                // 这一轮没读到就不参与判定：正在报警的点位掉线时不会自动解除，
                // 要等重新读到正常值，或者断开连接时 ClearActive 才会结束它
                if (!device.LatestValues.TryGetValue(point, out float value)) continue;

                AlarmType? alarmType = GetAlarmType(point, value);

                lock (syncRoot)
                {
                    bool active = activeMap.TryGetValue(point, out AlarmRecord? old);

                    // 报警类型变了（含恢复正常），先把旧记录关掉
                    if (active && old!.Type != alarmType)
                    {
                        activeMap.Remove(point);
                        version++;
                        active = false;

                        CloseRecord(old, point.Name + " 报警已解除（当前 " + Text(value) + point.Unit + "）");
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
                        version++;

                        writer.Enqueue((record, true));

                        LogManager.Write(LogType.Alarm, device.Name,
                            point.Name + " " + Text(value) + point.Unit
                            + (alarmType == AlarmType.High ? " 超过上限 " : " 低于下限 ")
                            + Text(record.LimitValue) + point.Unit);
                    }
                }
            }
        }

        // 关一条记录：补结束时间、入队等写库线程补上、写日志；集合里的移除由调用方做
        private static void CloseRecord(AlarmRecord record, string logContent)
        {
            record.EndTime = DateTime.Now;
            record.IsActive = false;

            writer.Enqueue((record, false));

            LogManager.Write(LogType.Alarm, record.DeviceName, logContent);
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

        // 程序退出前调用：不再接收新记录，把队列里剩下的写完
        public static void Flush()
        {
            writer.Flush();
        }

        // 逐条写：批次里只有一条，按 isInsert 分到插入还是补结束时间
        private static void SaveOne(List<(AlarmRecord Record, bool IsInsert)> batch)
        {
            (AlarmRecord record, bool isInsert) = batch[0];

            if (isInsert)
            {
                AlarmService.Insert(record);
            }
            else
            {
                AlarmService.Close(record);
            }
        }
    }
}
