using Modbus.Device;
using System.IO.Ports;
using System.Net.Sockets;

namespace MyModbusDemo
{
    // 一个通道 = 一条连接（IP:端口 或 一个 COM 口）
    // 通道下可以有多个从站，采集时改 SlaveId 轮流访问
    public class ModbusChannel
    {
        private TcpClient? client;
        private SerialPort? serialPort;
        private IModbusMaster? master;

        // 采集线程和界面线程都会用同一个 master，请求必须串行发
        // （TCP 客户端和串口都不支持并发请求，同时读会串包）
        private readonly object syncRoot = new object();

        // 从站地址，一般设备默认是 1
        public byte SlaveId { get; set; } = 1;

        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;

        public string SerialPortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public int DataBits { get; set; } = 8;
        public StopBits SerialStopBits { get; set; } = StopBits.One;

        public bool IsConnected
        {
            get
            {
                return (client != null && client.Connected)
                    || (serialPort != null && serialPort.IsOpen);
            }
        }

        public void Connect(string ip, int port)
        {
            if (IsConnected)
            {
                throw new Exception("已经连接了设备，请先断开");
            }

            IpAddress = ip;
            Port = port;

            client = new TcpClient();

            try
            {
                // 对端不在线时同步连接要等二十秒左右，自动重连时会把采集循环卡住，这里最多等 3 秒。
                // 必须 GetResult 真正等它：不等待的话这行直接跳过，连不上也拿不到原因，异常会延后到下面取流时
                client.ConnectAsync(ip, port).WaitAsync(TimeSpan.FromSeconds(3)).GetAwaiter().GetResult();
            }
            catch
            {
                client.Dispose();
                client = null;
                throw;
            }

            master = ModbusIpMaster.CreateIp(client);

            // 对端不回时不能无限等：单次读 500ms 超时，库内最多重发一次
            master.Transport.ReadTimeout = 500;
            master.Transport.Retries = 1;
        }

        public void ConnectSerial()
        {
            if (IsConnected)
            {
                throw new Exception("已经连接了设备，请先断开");
            }

            serialPort = new SerialPort(SerialPortName, BaudRate, Parity.None, DataBits, SerialStopBits);
            serialPort.Open();
            master = ModbusSerialMaster.CreateRtu(serialPort);

            // 串口同理：读超时防止设备无响应时一直卡住
            master.Transport.ReadTimeout = 500;
            master.Transport.Retries = 1;
        }

        public void Disconnect()
        {
            if (master != null)
            {
                master.Dispose();
                master = null;
            }

            if (client != null)
            {
                client.Close();
                client = null;
            }

            if (serialPort != null)
            {
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                }
                serialPort.Dispose();
                serialPort = null;
            }
        }

        // 每次读写前检查一下，没连接就直接抛异常，交给窗体去提示
        private IModbusMaster Master
        {
            get
            {
                if (master == null)
                {
                    throw new Exception("还没有连接设备，请先点击“创建主站”");
                }
                return master;
            }
        }

        // ==================== 读取 ====================

        public bool[] ReadCoils(ushort startAddress, ushort count)
        {
            lock (syncRoot)
            {
                return Master.ReadCoils(SlaveId, startAddress, count);
            }
        }

        public bool[] ReadDiscreteInputs(ushort startAddress, ushort count)
        {
            lock (syncRoot)
            {
                return Master.ReadInputs(SlaveId, startAddress, count);
            }
        }

        public ushort[] ReadHoldingRegisters(ushort startAddress, ushort count)
        {
            lock (syncRoot)
            {
                return Master.ReadHoldingRegisters(SlaveId, startAddress, count);
            }
        }

        public ushort[] ReadInputRegisters(ushort startAddress, ushort count)
        {
            lock (syncRoot)
            {
                return Master.ReadInputRegisters(SlaveId, startAddress, count);
            }
        }

        // ==================== 写入 ====================

        public void WriteSingleCoil(ushort address, bool value)
        {
            lock (syncRoot)
            {
                Master.WriteSingleCoil(SlaveId, address, value);
            }
        }

        public void WriteMultipleCoils(ushort startAddress, bool[] values)
        {
            lock (syncRoot)
            {
                Master.WriteMultipleCoils(SlaveId, startAddress, values);
            }
        }

        public void WriteSingleRegister(ushort address, ushort value)
        {
            lock (syncRoot)
            {
                Master.WriteSingleRegister(SlaveId, address, value);
            }
        }

        public void WriteMultipleRegisters(ushort startAddress, ushort[] values)
        {
            lock (syncRoot)
            {
                Master.WriteMultipleRegisters(SlaveId, startAddress, values);
            }
        }

        // ==================== 浮点数 ====================
        // 一个 float 占 2 个寄存器，默认高字在前（ABCD）
        // 如果读到的是乱码值，就把 highWordFirst 传成 false（CDAB）

        public float[] ReadFloat(ushort startAddress, ushort count, bool highWordFirst = true)
        {
            ushort[] data = ReadHoldingRegisters(startAddress, (ushort)(count * 2));
            float[] values = new float[count];

            for (int i = 0; i < count; i++)
            {
                values[i] = ToFloat(data[i * 2], data[i * 2 + 1], highWordFirst);
            }

            return values;
        }

        public void WriteFloat(ushort address, float value, bool highWordFirst = true)
        {
            ushort[] data = ToRegisters(value, highWordFirst);
            WriteMultipleRegisters(address, data);
        }

        public void WriteFloats(ushort address, float[] values, bool highWordFirst = true)
        {
            ushort[] data = new ushort[values.Length * 2];

            for (int i = 0; i < values.Length; i++)
            {
                ushort[] pair = ToRegisters(values[i], highWordFirst);
                data[i * 2] = pair[0];
                data[i * 2 + 1] = pair[1];
            }

            WriteMultipleRegisters(address, data);
        }

        // 两个寄存器 -> float（批量读时按地址切片也要用）
        public static float ToFloat(ushort first, ushort second, bool highWordFirst)
        {
            ushort high = highWordFirst ? first : second;
            ushort low = highWordFirst ? second : first;

            uint raw = ((uint)high << 16) | low;
            return BitConverter.ToSingle(BitConverter.GetBytes(raw), 0);
        }

        // float -> 两个寄存器
        private static ushort[] ToRegisters(float value, bool highWordFirst)
        {
            uint raw = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);
            ushort high = (ushort)(raw >> 16);
            ushort low = (ushort)(raw & 0xFFFF);

            return highWordFirst ? new ushort[] { high, low } : new ushort[] { low, high };
        }
    }
}
