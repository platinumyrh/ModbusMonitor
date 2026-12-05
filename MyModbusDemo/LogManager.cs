using MyModbusDemo.Data;
using MyModbusDemo.Entities;

namespace MyModbusDemo
{
    // 日志入口：调用方只管往队列里放，写库由后台线程批量做，不拖慢采集和界面
    public static class LogManager
    {
        private const int QueueCapacity = 5000;
        private const int BatchSize = 500;

        private static readonly DbWriter<LogEntry> writer =
            new DbWriter<LogEntry>(QueueCapacity, BatchSize, LogService.Insert);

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

        // 记一条日志：只入队，不碰数据库
        public static void Write(LogType type, string deviceName, string content)
        {
            writer.Enqueue(new LogEntry
            {
                LogTime = DateTime.Now,
                LogType = type,
                DeviceName = deviceName,
                Content = content
            });
        }

        // 程序退出前调用：不再接收新日志，把队列里剩下的写完
        public static void Flush()
        {
            writer.Flush();
        }
    }
}
