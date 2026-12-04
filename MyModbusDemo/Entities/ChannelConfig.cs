namespace MyModbusDemo.Entities
{
    // 一个连接（IP:端口 或 一个串口），运行时对应一个 ModbusChannel
    public class ChannelConfig
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public ConnectMode Mode { get; set; } = ConnectMode.Tcp;

        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;

        public string SerialPortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public int DataBits { get; set; } = 8;

        // 存 System.IO.Ports.StopBits 的整数值：One=1
        public int StopBits { get; set; } = 1;

        public List<DeviceConfig> Devices { get; set; } = new();
    }
}
