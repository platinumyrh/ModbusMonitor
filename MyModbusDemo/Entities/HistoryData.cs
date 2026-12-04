namespace MyModbusDemo.Entities
{
    // 一个采样：某个点位在某个时刻的值
    public class HistoryData
    {
        public long Id { get; set; }

        public int PointId { get; set; }

        public float Value { get; set; }

        public DateTime CollectTime { get; set; }
    }
}
