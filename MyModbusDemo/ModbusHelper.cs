using System.IO.Ports;

namespace MyModbusDemo
{
    // 单通道快捷方式：内部只有一个 ModbusChannel，给现在的单设备界面用
    // 多设备时直接 new ModbusChannel()，一个连接一个实例
    public static class ModbusHelper
    {
        public static ModbusChannel Channel { get; } = new ModbusChannel();

        public static ConnectMode Mode = ConnectMode.Tcp;

        public static byte SlaveId
        {
            get { return Channel.SlaveId; }
            set { Channel.SlaveId = value; }
        }

        public static string IpAddress
        {
            get { return Channel.IpAddress; }
            set { Channel.IpAddress = value; }
        }

        public static int Port
        {
            get { return Channel.Port; }
            set { Channel.Port = value; }
        }

        public static string SerialPortName
        {
            get { return Channel.SerialPortName; }
            set { Channel.SerialPortName = value; }
        }

        public static int BaudRate
        {
            get { return Channel.BaudRate; }
            set { Channel.BaudRate = value; }
        }

        public static int DataBits
        {
            get { return Channel.DataBits; }
            set { Channel.DataBits = value; }
        }

        public static StopBits SerialStopBits
        {
            get { return Channel.SerialStopBits; }
            set { Channel.SerialStopBits = value; }
        }

        public static bool IsConnected
        {
            get { return Channel.IsConnected; }
        }

        public static void Connect(string ip, int port)
        {
            Channel.Connect(ip, port);
        }

        public static void ConnectSerial()
        {
            Channel.ConnectSerial();
        }

        public static void Disconnect()
        {
            Channel.Disconnect();
        }

        // ==================== 读取 ====================

        public static bool[] ReadCoils(ushort startAddress, ushort count)
        {
            return Channel.ReadCoils(startAddress, count);
        }

        public static bool[] ReadDiscreteInputs(ushort startAddress, ushort count)
        {
            return Channel.ReadDiscreteInputs(startAddress, count);
        }

        public static ushort[] ReadHoldingRegisters(ushort startAddress, ushort count)
        {
            return Channel.ReadHoldingRegisters(startAddress, count);
        }

        public static ushort[] ReadInputRegisters(ushort startAddress, ushort count)
        {
            return Channel.ReadInputRegisters(startAddress, count);
        }

        // ==================== 写入 ====================

        public static void WriteSingleCoil(ushort address, bool value)
        {
            Channel.WriteSingleCoil(address, value);
        }

        public static void WriteMultipleCoils(ushort startAddress, bool[] values)
        {
            Channel.WriteMultipleCoils(startAddress, values);
        }

        public static void WriteSingleRegister(ushort address, ushort value)
        {
            Channel.WriteSingleRegister(address, value);
        }

        public static void WriteMultipleRegisters(ushort startAddress, ushort[] values)
        {
            Channel.WriteMultipleRegisters(startAddress, values);
        }

        // ==================== 浮点数 ====================

        public static float[] ReadFloat(ushort startAddress, ushort count, bool highWordFirst = true)
        {
            return Channel.ReadFloat(startAddress, count, highWordFirst);
        }

        public static void WriteFloat(ushort address, float value, bool highWordFirst = true)
        {
            Channel.WriteFloat(address, value, highWordFirst);
        }

        public static void WriteFloats(ushort address, float[] values, bool highWordFirst = true)
        {
            Channel.WriteFloats(address, values, highWordFirst);
        }
    }

    public enum ConnectMode
    {
        Tcp,
        Serial
    }
}
