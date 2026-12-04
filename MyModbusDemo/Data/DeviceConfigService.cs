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
                foreach (DeviceConfig deviceConfig in channelConfig.Devices.OrderBy(d => d.Id))
                {
                    // 顶栏现在只建一条连接，所以设备统一挂在主站通道上；以后多通道时按 ChannelId 各建一个
                    Device device = new Device(ModbusHelper.Channel)
                    {
                        Name = deviceConfig.Name,
                        SlaveId = deviceConfig.SlaveId,
                        PollInterval = deviceConfig.PollInterval,
                        Mode = channelConfig.Mode,
                        IpAddress = channelConfig.IpAddress,
                        Port = channelConfig.Port,
                        SerialPortName = channelConfig.SerialPortName,
                        BaudRate = channelConfig.BaudRate,
                        DataBits = channelConfig.DataBits,
                        SerialStopBits = (StopBits)channelConfig.StopBits
                    };

                    foreach (DevicePointConfig pointConfig in deviceConfig.Points.OrderBy(p => p.Id))
                    {
                        device.Points.Add(new DevicePoint
                        {
                            Id = pointConfig.Id,
                            Name = pointConfig.Name,
                            Address = (ushort)pointConfig.Address,
                            Type = pointConfig.Type,
                            HighWordFirst = pointConfig.HighWordFirst,
                            Unit = pointConfig.Unit,
                            HighLimit = pointConfig.HighLimit,
                            LowLimit = pointConfig.LowLimit
                        });
                    }

                    devices.Add(device);
                }
            }

            return devices;
        }
    }
}
