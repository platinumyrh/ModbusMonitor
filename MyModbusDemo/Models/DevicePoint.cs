namespace MyModbusDemo.Models
{
    public enum PointType
    {
        Int,
        Float
    }

    // 一个采集点：从保持寄存器里读一个值
    public class DevicePoint
    {
        // 数据库里 DevicePoints 表的主键，历史数据按它归属点位
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public ushort Address { get; set; }
        public PointType Type { get; set; } = PointType.Int;

        // 只对 Float 有用：true = 高字在前（ABCD），false = 低字在前（CDAB）
        public bool HighWordFirst { get; set; } = true;

        public string Unit { get; set; } = "";

        // 报警阈值，null 表示这个方向不判
        public float? HighLimit { get; set; }
        public float? LowLimit { get; set; }
    }
}
