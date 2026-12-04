using MyModbusDemo.Data;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 泵站设备表：界面和采集线程共用同一份定义，启动时从数据库读
    public static class DeviceStore
    {
        public static List<Device> Devices { get; } = LoadDevices();

        // 读不到配置时给个提示，界面照常起来（只是没有设备）
        private static List<Device> LoadDevices()
        {
            try
            {
                return DeviceConfigService.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取设备配置失败：" + ex.Message);
                return new List<Device>();
            }
        }
    }
}
