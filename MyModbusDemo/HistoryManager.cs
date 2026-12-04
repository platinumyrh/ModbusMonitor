using System.Collections.Concurrent;
using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 历史采样：每满 10 秒把各点位的当前值放进队列，后台线程批量写库
    public static class HistoryManager
    {
        private const int SampleIntervalSeconds = 10;
        private const int QueueCapacity = 20000;
        private const int BatchSize = 1000;
        private const int MaxRetry = 3;

        private static readonly BlockingCollection<HistoryData> queue = new BlockingCollection<HistoryData>(QueueCapacity);

        private static readonly Task consumer;

        private static int droppedCount;

        // 上一次存样的时间，只在采集线程里读写
        private static DateTime lastSampleTime;

        // 队列满、或者写库重试后仍失败时被丢掉的条数
        public static int DroppedCount
        {
            get { return Interlocked.CompareExchange(ref droppedCount, 0, 0); }
        }

        // 最近一次写库失败的原因，成功后清空
        public static string LastDbError { get; private set; } = "";

        static HistoryManager()
        {
            // 这个循环大部分时间在等队列，用独立线程，不占线程池
            consumer = Task.Factory.StartNew(Consume, TaskCreationOptions.LongRunning);
        }

        // 每轮采集结束后调用：没满 10 秒直接返回，所以调用方不用自己算时间
        public static void Sample(List<Device> devices)
        {
            DateTime now = DateTime.Now;
            if (now - lastSampleTime < TimeSpan.FromSeconds(SampleIntervalSeconds)) return;
            lastSampleTime = now;

            foreach (Device device in devices)
            {
                // 离线的设备不存：LatestValues 里还是掉线前的旧值，存进去会让曲线看起来一直在采集
                if (!device.IsOnline) continue;

                foreach (DevicePoint point in device.Points)
                {
                    // 这一轮没读到的点位不存，图上那一段会缺数据
                    if (!device.LatestValues.TryGetValue(point, out float value)) continue;

                    HistoryData sample = new HistoryData
                    {
                        PointId = point.Id,
                        Value = value,
                        CollectTime = now
                    };

                    if (!queue.TryAdd(sample))
                    {
                        Interlocked.Increment(ref droppedCount);
                    }
                }
            }
        }

        // 程序退出前调用：不再接收新采样，把队列里剩下的写完
        public static void Flush()
        {
            queue.CompleteAdding();
            consumer.Wait(5000);
        }

        private static void Consume()
        {
            // 队列空时这里会挂起，不占 CPU；CompleteAdding 之后循环自然结束
            foreach (HistoryData sample in queue.GetConsumingEnumerable())
            {
                List<HistoryData> batch = new List<HistoryData> { sample };

                // 第一条已经等到了，队列里还攒着的顺手取走，凑成一批
                while (batch.Count < BatchSize && queue.TryTake(out HistoryData? more))
                {
                    batch.Add(more);
                }

                Save(batch);
            }
        }

        private static void Save(List<HistoryData> batch)
        {
            for (int attempt = 1; attempt <= MaxRetry; attempt++)
            {
                try
                {
                    HistoryService.Insert(batch);
                    LastDbError = "";
                    return;
                }
                catch (Exception ex)
                {
                    // 写库失败不能抛回采集线程；重试几次还不行就整批丢掉并计数
                    LastDbError = ex.InnerException?.Message ?? ex.Message;

                    if (attempt == MaxRetry)
                    {
                        Interlocked.Add(ref droppedCount, batch.Count);
                        return;
                    }

                    Thread.Sleep(1000);
                }
            }
        }
    }
}
