using System.Collections.Concurrent;
using System.IO.Ports;
using Modbus;

namespace MyModbusDemo.Models
{
    // 一台设备 = 一个从站 + 一组采集点，内部自己持有一个连接通道
    public class Device
    {
        public string Name { get; set; } = "设备1";
        public ConnectMode Mode { get; set; } = ConnectMode.Tcp;

        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;

        public string SerialPortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public int DataBits { get; set; } = 8;
        public StopBits SerialStopBits { get; set; } = StopBits.One;

        public byte SlaveId { get; set; } = 1;
        public int PollInterval { get; set; } = 1000;

        public List<DevicePoint> Points { get; } = new List<DevicePoint>();

        // 点位增删在界面线程、遍历在采集线程，取快照和移除都要过这把锁
        private readonly object pointsLock = new object();

        // 同一个连接（同一个 IP:端口 或 同一个串口）下的设备要共用一个通道
        public ModbusChannel Channel { get; }

        // 采集线程写、界面线程读，用线程安全的字典存最新值
        public ConcurrentDictionary<DevicePoint, float> LatestValues { get; } = new ConcurrentDictionary<DevicePoint, float>();

        public bool IsOnline { get; set; }

        // 新增的设备为 true，首轮采集跑完后置 false：新增后到第一轮之前显示"连接中"；
        // 启动时从库里读出来的设备不算新增，没连接时就是离线
        public bool IsNew { get; set; }

        // 设备管理里停用后为 false：采集线程跳过它，界面上显示"已停用"而不是在线/离线
        public bool Enabled { get; set; } = true;

        // 数据库里 Devices 表的主键，设备管理按它写回配置
        public int Id { get; set; }

        public DateTime LastCollectTime { get; set; }

        // 最近一次采集失败的原因，成功后清空；日志页后面直接展示
        public string LastError { get; set; } = "";

        public Device()
        {
            Channel = new ModbusChannel();
        }

        public Device(ModbusChannel channel)
        {
            Channel = channel;
        }

        public bool IsConnected
        {
            get { return Channel.IsConnected; }
        }

        // 采集线程和界面都只读快照，避免遍历时被设备管理页增删点位打断
        public DevicePoint[] PointSnapshot()
        {
            lock (pointsLock)
            {
                return Points.ToArray();
            }
        }

        public void AddPoint(DevicePoint point)
        {
            lock (pointsLock)
            {
                Points.Add(point);
            }
        }

        public void RemovePoint(DevicePoint point)
        {
            lock (pointsLock)
            {
                Points.Remove(point);
            }
        }

        public void Connect()
        {
            if (Mode == ConnectMode.Tcp)
            {
                Channel.Connect(IpAddress, Port);
            }
            else
            {
                Channel.SerialPortName = SerialPortName;
                Channel.BaudRate = BaudRate;
                Channel.DataBits = DataBits;
                Channel.SerialStopBits = SerialStopBits;
                Channel.ConnectSerial();
            }
        }

        public void Disconnect()
        {
            Channel.Disconnect();
        }

        // 读一个点位：Int 直接取寄存器值，Float 按字序拼成浮点数
        public float ReadPoint(DevicePoint point)
        {
            Channel.SlaveId = SlaveId;

            if (point.Type == PointType.Float)
            {
                return Channel.ReadFloat(point.Address, 1, point.HighWordFirst)[0];
            }

            return Channel.ReadHoldingRegisters(point.Address, 1)[0];
        }

        // 批量读：地址相邻的点位合成一个寄存器块，每块只发一次请求
        // 返回读取失败的点位说明，全部读到返回空字符串
        public string ReadAllPoints()
        {
            Channel.SlaveId = SlaveId;

            // 停用的点位不参与分块，这一轮一个请求都不发
            List<DevicePoint> sorted = new List<DevicePoint>();
            foreach (DevicePoint point in PointSnapshot())
            {
                if (point.Enabled) sorted.Add(point);
            }

            sorted.Sort((a, b) => a.Address.CompareTo(b.Address));

            List<string> failures = new List<string>();

            int i = 0;
            while (i < sorted.Count)
            {
                // 上一个点的结束地址正好是下一个点的起始地址，就并进同一块
                ushort start = sorted[i].Address;
                ushort end = EndAddress(sorted[i]);

                int j = i + 1;
                while (j < sorted.Count && sorted[j].Address == end)
                {
                    end = EndAddress(sorted[j]);
                    j++;
                }

                ushort[] data;
                try
                {
                    data = Channel.ReadHoldingRegisters(start, (ushort)(end - start));
                }
                catch (SlaveException)
                {
                    // 块里只有一个点时逐点读就是原样再读一次，直接抛出去
                    if (j - i == 1)
                    {
                        // 这轮没读到就把旧值删掉：留着的话，历史采样和报警判定会把它当本轮的新值
                        LatestValues.TryRemove(sorted[i], out _);
                        throw;
                    }

                    // 从站回了异常码才降级逐点读，把配置错的点和正常的点分开
                    // 超时、断连不降级：设备根本没回话，逐点读只会把等待时间按点数翻倍
                    if (ReadOneByOne(sorted, i, j, failures) == 0) throw;

                    i = j;
                    continue;
                }

                for (int k = i; k < j; k++)
                {
                    DevicePoint point = sorted[k];
                    int offset = point.Address - start;

                    if (point.Type == PointType.Float)
                    {
                        LatestValues[point] = ModbusChannel.ToFloat(data[offset], data[offset + 1], point.HighWordFirst);
                    }
                    else
                    {
                        LatestValues[point] = data[offset];
                    }
                }

                i = j;
            }

            return failures.Count == 0 ? "" : "点位读取失败：" + string.Join("，", failures);
        }

        // 逐点读 [from, to) 范围的点位，失败的记进 failures，返回读到的个数
        private int ReadOneByOne(List<DevicePoint> points, int from, int to, List<string> failures)
        {
            int success = 0;

            for (int k = from; k < to; k++)
            {
                DevicePoint point = points[k];

                try
                {
                    LatestValues[point] = ReadPoint(point);
                    success++;
                }
                catch (SlaveException ex)
                {
                    failures.Add(point.Name + "（从站异常码 " + ex.SlaveExceptionCode + "）");

                    // 同上：失败点位不留旧值
                    LatestValues.TryRemove(point, out _);
                }
            }

            return success;
        }

        // 点位占用的寄存器数：Float 占 2 个，Int 占 1 个
        private static ushort EndAddress(DevicePoint point)
        {
            return (ushort)(point.Address + (point.Type == PointType.Float ? 2 : 1));
        }
    }
}
