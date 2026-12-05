using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;
using System.IO.Ports;

namespace MyModbusDemo.Data
{
    // 把库里的 通道/设备/点位 三张表组装成采集用的运行时对象
    public static class DeviceConfigService
    {
        public static List<Device> Load()
        {
            using AppDbContext db = new AppDbContext();

            List<ChannelConfig> channels = db.Channels
                .Include(c => c.Devices)
                .ThenInclude(d => d.Points)
                .AsNoTracking()
                .ToList();

            List<Device> devices = new List<Device>();

            foreach (ChannelConfig channelConfig in channels)
            {
                foreach (DeviceConfig deviceConfig in channelConfig.Devices.Where(d => !d.IsDeleted).OrderBy(d => d.Id))
                {
                    devices.Add(Build(deviceConfig, channelConfig));
                }
            }

            return devices;
        }

        // 新增设备后读回这一台：库里存了什么就用什么，不在内存里另拼一份
        public static Device LoadDevice(int deviceId)
        {
            using AppDbContext db = new AppDbContext();

            DeviceConfig? deviceConfig = db.Devices
                .AsNoTracking()
                .Include(d => d.Channel)
                .Include(d => d.Points)
                .FirstOrDefault(d => d.Id == deviceId);

            if (deviceConfig == null) throw new Exception("库里找不到设备 " + deviceId);

            return Build(deviceConfig, deviceConfig.Channel);
        }

        // 把库里的设备和它所属的通道组装成采集用的运行时对象
        private static Device Build(DeviceConfig deviceConfig, ChannelConfig channelConfig)
        {
            // 顶栏现在只建一条连接，所以设备统一挂在主站通道上；以后多通道时按 ChannelId 各建一个
            Device device = new Device(ModbusHelper.Channel)
            {
                Id = deviceConfig.Id,
                Name = deviceConfig.Name,
                SlaveId = deviceConfig.SlaveId,
                PollInterval = deviceConfig.PollInterval,
                Enabled = deviceConfig.Enabled,
                Mode = channelConfig.Mode,
                IpAddress = channelConfig.IpAddress,
                Port = channelConfig.Port,
                SerialPortName = channelConfig.SerialPortName,
                BaudRate = channelConfig.BaudRate,
                DataBits = channelConfig.DataBits,
                SerialStopBits = (StopBits)channelConfig.StopBits
            };

            foreach (DevicePointConfig pointConfig in deviceConfig.Points.Where(p => !p.IsDeleted).OrderBy(p => p.Id))
            {
                device.Points.Add(BuildPoint(pointConfig));
            }

            return device;
        }

        // 把库里的点位组装成采集用的运行时对象
        private static DevicePoint BuildPoint(DevicePointConfig pointConfig)
        {
            return new DevicePoint
            {
                Id = pointConfig.Id,
                Name = pointConfig.Name,
                Address = (ushort)pointConfig.Address,
                Type = pointConfig.Type,
                HighWordFirst = pointConfig.HighWordFirst,
                Unit = pointConfig.Unit,
                HighLimit = pointConfig.HighLimit,
                LowLimit = pointConfig.LowLimit,
                Enabled = pointConfig.Enabled
            };
        }

        // 设备管理页新增设备：设备和点位一次写进库，返回新设备的 Id
        public static int AddDevice(string name, byte slaveId, List<DevicePointConfig> points)
        {
            using AppDbContext db = new AppDbContext();

            // 现在只有一个通道，固定挂在现有那条上
            if (!db.Channels.Any()) throw new Exception("库里还没有通道配置，先建一条通道");
            int channelId = db.Channels.OrderBy(c => c.Id).Select(c => c.Id).First();

            DeviceConfig device = new DeviceConfig
            {
                ChannelId = channelId,
                Name = name,
                SlaveId = slaveId,
                Points = points
            };

            db.Devices.Add(device);
            db.SaveChanges();

            return device.Id;
        }

        // 设备管理页给已有设备加一个点位：写库后返回新点位的 Id
        public static int AddPoint(int deviceId, DevicePointConfig point)
        {
            using AppDbContext db = new AppDbContext();

            point.DeviceId = deviceId;

            db.DevicePoints.Add(point);
            db.SaveChanges();

            return point.Id;
        }

        // 新增点位后读回这一行：库里存了什么就用什么，不在内存里另拼一份
        public static DevicePoint LoadPoint(int pointId)
        {
            using AppDbContext db = new AppDbContext();

            DevicePointConfig? pointConfig = db.DevicePoints
                .AsNoTracking()
                .FirstOrDefault(p => p.Id == pointId);

            if (pointConfig == null) throw new Exception("库里找不到点位 " + pointId);

            return BuildPoint(pointConfig);
        }

        // 设备管理页切换启用状态：只改这一列，不动设备和点位
        public static void SetEnabled(int deviceId, bool enabled)
        {
            using AppDbContext db = new AppDbContext();

            db.Devices
                .Where(d => d.Id == deviceId)
                .ExecuteUpdate(s => s.SetProperty(d => d.Enabled, enabled));
        }

        // 设备管理页切换点位启用状态
        public static void SetPointEnabled(int pointId, bool enabled)
        {
            using AppDbContext db = new AppDbContext();

            db.DevicePoints
                .Where(p => p.Id == pointId)
                .ExecuteUpdate(s => s.SetProperty(p => p.Enabled, enabled));
        }

        // 设备管理页修改设备：只改这两列，点位不动
        public static void UpdateDevice(int deviceId, string name, byte slaveId)
        {
            using AppDbContext db = new AppDbContext();

            db.Devices
                .Where(d => d.Id == deviceId)
                .ExecuteUpdate(s => s
                    .SetProperty(d => d.Name, name)
                    .SetProperty(d => d.SlaveId, slaveId));
        }

        // 设备管理页修改点位：按 Id 更新同一行，历史采样和报警记录靠这个 Id 归属，不能删了重建
        public static void UpdatePoint(int pointId, string name, int address, PointType type,
            bool highWordFirst, string unit, float? highLimit, float? lowLimit)
        {
            using AppDbContext db = new AppDbContext();

            db.DevicePoints
                .Where(p => p.Id == pointId)
                .ExecuteUpdate(s => s
                    .SetProperty(p => p.Name, name)
                    .SetProperty(p => p.Address, address)
                    .SetProperty(p => p.Type, type)
                    .SetProperty(p => p.HighWordFirst, highWordFirst)
                    .SetProperty(p => p.Unit, unit)
                    .SetProperty(p => p.HighLimit, highLimit)
                    .SetProperty(p => p.LowLimit, lowLimit));
        }

        // 设备管理页删除设备：设备和它名下的点位一起标记，历史采样和报警记录不动
        public static void SetDeleted(int deviceId)
        {
            using AppDbContext db = new AppDbContext();

            db.Devices
                .Where(d => d.Id == deviceId)
                .ExecuteUpdate(s => s.SetProperty(d => d.IsDeleted, true));

            db.DevicePoints
                .Where(p => p.DeviceId == deviceId)
                .ExecuteUpdate(s => s.SetProperty(p => p.IsDeleted, true));
        }

        // 设备管理页删除单个点位
        public static void SetPointDeleted(int pointId)
        {
            using AppDbContext db = new AppDbContext();

            db.DevicePoints
                .Where(p => p.Id == pointId)
                .ExecuteUpdate(s => s.SetProperty(p => p.IsDeleted, true));
        }

        // 历史曲线页勾上"显示已删除的点位"时用：只带画图要用的字段，阈值已经查不出来了
        public static List<(string DeviceName, DevicePoint Point)> LoadDeletedPoints()
        {
            using AppDbContext db = new AppDbContext();

            List<DevicePointConfig> deleted = db.DevicePoints
                .AsNoTracking()
                .Include(p => p.Device)
                .Where(p => p.IsDeleted)
                .ToList();

            List<(string DeviceName, DevicePoint Point)> points = new List<(string DeviceName, DevicePoint Point)>();

            foreach (DevicePointConfig pointConfig in deleted)
            {
                points.Add((pointConfig.Device.Name, new DevicePoint
                {
                    Id = pointConfig.Id,
                    Name = pointConfig.Name,
                    Unit = pointConfig.Unit,
                    IsDeleted = true
                }));
            }

            return points;
        }
    }
}
