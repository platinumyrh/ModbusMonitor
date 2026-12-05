using MyModbusDemo.Models;

namespace MyModbusDemo.Entities
{
    // 一个采集点，属于某台设备
    public class DevicePointConfig
    {
        public int Id { get; set; }

        public int DeviceId { get; set; }

        public string Name { get; set; } = "";

        // Modbus 地址范围 0~65535，用 int 存，加载时再转成 ushort
        public int Address { get; set; }

        public PointType Type { get; set; } = PointType.Int;

        public bool HighWordFirst { get; set; } = true;

        public string Unit { get; set; } = "";

        public float? HighLimit { get; set; }

        public float? LowLimit { get; set; }

        // 停用后采集时不再读这个点位
        public bool Enabled { get; set; } = true;

        // 删除后不再加载：历史采样和报警记录留着不动
        public bool IsDeleted { get; set; }

        public DeviceConfig Device { get; set; } = null!;
    }
}
