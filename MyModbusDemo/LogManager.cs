using System.Collections.Concurrent;
using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 日志入口：调用方只管往队列里放，写库由后台线程批量做，不拖慢采集和界面
    public static class LogManager
    {
        private const int QueueCapacity = 5000;
        private const int BatchSize = 500;
        private const int MaxRetry = 3;

        private static readonly BlockingCollection<LogEntry> queue = new BlockingCollection<LogEntry>(QueueCapacity);

        private static readonly Task consumer;

        private static int droppedCount;

        // 队列满、或者写库重试后仍失败时被丢掉的条数
        public static int DroppedCount
        {
            get { return Interlocked.CompareExchange(ref droppedCount, 0, 0); }
        }

        // 最近一次写库失败的原因，成功后清空
        public static string LastDbError { get; private set; } = "";

        static LogManager()
        {
            // 这个循环大部分时间在等队列，用独立线程，不占线程池
            consumer = Task.Factory.StartNew(Consume, TaskCreationOptions.LongRunning);
        }

        // 记一条日志：只入队，不碰数据库
        public static void Write(LogType type, string deviceName, string content)
        {
            if (queue.IsAddingCompleted) return;

            LogEntry entry = new LogEntry
            {
                LogTime = DateTime.Now,
                LogType = type,
                DeviceName = deviceName,
                Content = content
            };

            // 队列满说明数据库一直写不进去：宁可丢日志，也不能把采集线程堵在这里
            if (!queue.TryAdd(entry))
            {
                Interlocked.Increment(ref droppedCount);
            }
        }

        // 程序退出前调用：不再接收新日志，把队列里剩下的写完
        public static void Flush()
        {
            queue.CompleteAdding();
            consumer.Wait(5000);
        }

        private static void Consume()
        {
            // 队列空时这里会挂起，不占 CPU；CompleteAdding 之后循环自然结束
            foreach (LogEntry entry in queue.GetConsumingEnumerable())
            {
                List<LogEntry> batch = new List<LogEntry> { entry };

                // 第一条已经等到了，队列里还攒着的顺手取走，凑成一批
                while (batch.Count < BatchSize && queue.TryTake(out LogEntry? more))
                {
                    batch.Add(more);
                }

                Save(batch);
            }
        }

        private static void Save(List<LogEntry> batch)
        {
            for (int attempt = 1; attempt <= MaxRetry; attempt++)
            {
                try
                {
                    LogService.Insert(batch);
                    LastDbError = "";
                    return;
                }
                catch (Exception ex)
                {
                    // 写库失败不能抛回采集线程；重试几次还不行就整批丢掉并计数
                    // 外层是 EF 的套话，真正的原因在 InnerException 里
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
