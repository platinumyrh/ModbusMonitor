namespace MyModbusDemo.Entities
{
    // 一台设备（一个从站），挂在某个连接下
    public class DeviceConfig
    {
        public int Id { get; set; }

        public int ChannelId { get; set; }

        public string Name { get; set; } = "";

        public byte SlaveId { get; set; } = 1;

        public int PollInterval { get; set; } = 1000;

        public ChannelConfig Channel { get; set; } = null!;

        public List<DevicePointConfig> Points { get; set; } = new();
    }
}
