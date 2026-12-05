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

        // 用户是否希望保持连接：创建主站成功后置 true，点“断开”置 false。
        // 只有它为 true 时采集线程才会自动重连，所以程序刚打开、用户主动断开都不会触发重连
        public static bool WantConnected { get; set; }

        // 当前连续重连次数，重连成功后清零；顶栏用它显示“重连中”
        public static int ReconnectAttempts { get; set; }

        // 最近一次重连失败的原因
        public static string LastReconnectError { get; private set; } = "";

        // 按上次的连接参数重连一次，成功返回 true
        public static bool TryReconnect()
        {
            // 旧 master 和 socket 已经废了，不先清掉 Connect 会直接抛“已经连接了设备”
            Disconnect();

            try
            {
                if (Mode == ConnectMode.Tcp)
                {
                    Channel.Connect(Channel.IpAddress, Channel.Port);
                }
                else
                {
                    Channel.ConnectSerial();
                }

                LastReconnectError = "";
                return true;
            }
            catch (Exception ex)
            {
                LastReconnectError = ex.GetType().Name + "：" + ex.Message;
                return false;
            }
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
