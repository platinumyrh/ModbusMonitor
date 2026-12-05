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

        private static readonly DbWriter<HistoryData> writer =
            new DbWriter<HistoryData>(QueueCapacity, BatchSize, HistoryService.Insert);

        // 上一次存样的时间，只在采集线程里读写
        private static DateTime lastSampleTime;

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

        // 每轮采集结束后调用：没满 10 秒直接返回，所以调用方不用自己算时间
        public static void Sample(IReadOnlyList<Device> devices)
        {
            DateTime now = DateTime.Now;
            if (now - lastSampleTime < TimeSpan.FromSeconds(SampleIntervalSeconds)) return;
            lastSampleTime = now;

            foreach (Device device in devices)
            {
                // 离线的设备不存：LatestValues 里还是掉线前的旧值，存进去会让曲线看起来一直在采集
                if (!device.IsOnline) continue;

                foreach (DevicePoint point in device.PointSnapshot())
                {
                    // 这一轮没读到的点位不存，图上那一段会缺数据
                    if (!device.LatestValues.TryGetValue(point, out float value)) continue;

                    writer.Enqueue(new HistoryData
                    {
                        PointId = point.Id,
                        Value = value,
                        CollectTime = now
                    });
                }
            }
        }

        // 程序退出前调用：不再接收新采样，把队列里剩下的写完
        public static void Flush()
        {
            writer.Flush();
        }
    }
}
