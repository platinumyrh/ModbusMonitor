namespace MyModbusDemo
{
    public enum AlarmType
    {
        High,
        Low
    }

    // 一条报警记录：产生时插入，恢复时补结束时间
    public class AlarmRecord
    {
        public string DeviceName { get; set; } = "";
        public string PointName { get; set; } = "";
        public AlarmType Type { get; set; }
        public float TriggerValue { get; set; }
        public float LimitValue { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsActive { get; set; }
    }
}
