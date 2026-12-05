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

        // 停用后采集线程不再读这台设备
        public bool Enabled { get; set; } = true;

        // 删除后不再加载：历史采样和报警记录留着不动
        public bool IsDeleted { get; set; }

        public ChannelConfig Channel { get; set; } = null!;

        public List<DevicePointConfig> Points { get; set; } = new();
    }
}
