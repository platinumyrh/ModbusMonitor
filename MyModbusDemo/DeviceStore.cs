using System.Collections.Concurrent;
using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 泵站设备表：界面和采集线程共用同一份定义，启动时从数据库读
    public static class DeviceStore
    {
        // 按设备 Id 存：采集线程每轮取快照遍历，设备管理页增删设备不用停采集
        public static ConcurrentDictionary<int, Device> Devices { get; } = LoadDevices();

        private static int version;

        // 设备清单每变一次就加一，监控页和曲线页据此重建卡片和勾选列表
        public static int Version
        {
            get { return version; }
        }

        // 按 Id 排序取一份快照：字典遍历无序，界面和采集线程都靠它保证顺序稳定
        public static Device[] Snapshot()
        {
            return Devices.Values.OrderBy(d => d.Id).ToArray();
        }

        // 读不到配置时给个提示，界面照常起来（只是没有设备）
        private static ConcurrentDictionary<int, Device> LoadDevices()
        {
            ConcurrentDictionary<int, Device> devices = new ConcurrentDictionary<int, Device>();

            try
            {
                foreach (Device device in DeviceConfigService.Load())
                {
                    devices[device.Id] = device;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取设备配置失败：" + ex.Message);
            }

            return devices;
        }

        // 设备管理页调用：停用后采集线程不再读它，启用后下一轮恢复采集
        public static void SetEnabled(Device device, bool enabled)
        {
            if (device.Enabled == enabled) return;

            DeviceConfigService.SetEnabled(device.Id, enabled);
            device.Enabled = enabled;

            if (!enabled)
            {
                // 停用：在线标记和活动报警都清掉，界面上显示"已停用"而不是"离线"
                device.IsOnline = false;
                AlarmManager.ClearActive(device);
            }

            LogManager.Write(LogType.Operation, device.Name, enabled ? "设备已启用" : "设备已停用");
        }

        // 设备管理页调用：停用后采集时跳过这个点位
        public static void SetPointEnabled(Device device, DevicePoint point, bool enabled)
        {
            if (point.Enabled == enabled) return;

            DeviceConfigService.SetPointEnabled(point.Id, enabled);
            point.Enabled = enabled;

            if (!enabled)
            {
                // 旧值不清掉的话，历史采样、报警判定和界面会继续拿停用前的数据干活
                device.LatestValues.TryRemove(point, out _);
                AlarmManager.ClearActive(point);
            }

            LogManager.Write(LogType.Operation, device.Name, point.Name + (enabled ? " 点位已启用" : " 点位已停用"));
        }

        // 设备管理页调用：改设备名和从站号，写库后同步改内存对象，采集下一轮就用新值
        public static void Update(Device device, string name, byte slaveId)
        {
            DeviceConfigService.UpdateDevice(device.Id, name, slaveId);

            device.Name = name;
            device.SlaveId = slaveId;

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, "设备信息已修改");
        }

        // 设备管理页调用：改点位信息和阈值，按 Id 更新同一行，历史采样和报警记录都还挂在这个 Id 上
        public static void UpdatePoint(Device device, DevicePoint point, string name, ushort address, PointType type,
            bool highWordFirst, string unit, float? highLimit, float? lowLimit)
        {
            // 地址、类型或字序变了，之前读到的值就是错位的
            bool valueStale = point.Address != address || point.Type != type || point.HighWordFirst != highWordFirst;

            DeviceConfigService.UpdatePoint(point.Id, name, address, type, highWordFirst, unit, highLimit, lowLimit);

            point.Name = name;
            point.Address = address;
            point.Type = type;
            point.HighWordFirst = highWordFirst;
            point.Unit = unit;
            point.HighLimit = highLimit;
            point.LowLimit = lowLimit;

            if (valueStale)
            {
                device.LatestValues.TryRemove(point, out _);
                AlarmManager.ClearActive(point);
            }

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, name + " 点位已修改");
        }

        // 设备管理页调用：新增设备，先写库再把库里那一行读回内存；新设备标记为新增，首轮采集前显示"连接中"
        public static void Add(string name, byte slaveId, List<DevicePointConfig> points)
        {
            int id = DeviceConfigService.AddDevice(name, slaveId, points);

            Device device = DeviceConfigService.LoadDevice(id);
            device.IsNew = true;

            Devices[id] = device;

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, "设备已添加，等待首轮采集");
        }

        // 设备管理页调用：给已有设备加一个点位，写库后把库里那一行读回内存；采集下一轮就会读它
        public static void AddPoint(Device device, string name, ushort address, PointType type,
            bool highWordFirst, string unit, float? highLimit, float? lowLimit)
        {
            DevicePointConfig pointConfig = new DevicePointConfig
            {
                Name = name,
                Address = address,
                Type = type,
                HighWordFirst = highWordFirst,
                Unit = unit,
                HighLimit = highLimit,
                LowLimit = lowLimit
            };

            int id = DeviceConfigService.AddPoint(device.Id, pointConfig);
            DevicePoint point = DeviceConfigService.LoadPoint(id);

            device.AddPoint(point);

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, point.Name + " 点位已添加");
        }

        // 设备管理页调用：软删除，历史采样和报警记录留着不动
        public static void Remove(Device device)
        {
            DeviceConfigService.SetDeleted(device.Id);

            if (!Devices.TryRemove(device.Id, out _)) return;

            // 通道是所有设备共用的，删除一台设备不能断连接
            foreach (DevicePoint point in device.PointSnapshot())
            {
                device.LatestValues.TryRemove(point, out _);
            }

            AlarmManager.ClearActive(device);

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, "设备已删除");
        }

        // 设备管理页调用：软删除单个点位
        public static void RemovePoint(Device device, DevicePoint point)
        {
            DeviceConfigService.SetPointDeleted(point.Id);

            device.RemovePoint(point);
            device.LatestValues.TryRemove(point, out _);
            AlarmManager.ClearActive(point);

            Interlocked.Increment(ref version);
            LogManager.Write(LogType.Operation, device.Name, point.Name + " 点位已删除");
        }
    }
}
