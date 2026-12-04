using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class MainForm : Form
    {
        Form_Serial serial = new Form_Serial();
        Form_Tcp tcp = new Form_Tcp();

        public MainForm()
        {
            InitializeComponent();

            Timer_Status.Start();
        }

        // 五个页面叠在同一个位置，同一时间只显示一个
        private void ShowPage(UserControl page)
        {
            Uc_Monitor.Visible = page == Uc_Monitor;
            Uc_Curve.Visible = page == Uc_Curve;
            Uc_Alarm.Visible = page == Uc_Alarm;
            Uc_Log.Visible = page == Uc_Log;
            Uc_Device.Visible = page == Uc_Device;
        }

        private void Btn_NavMonitor_Click(object sender, EventArgs e)
        {
            ShowPage(Uc_Monitor);
        }

        private void Btn_NavCurve_Click(object sender, EventArgs e)
        {
            ShowPage(Uc_Curve);
        }

        private void Btn_NavAlarm_Click(object sender, EventArgs e)
        {
            ShowPage(Uc_Alarm);
        }

        private void Btn_NavLog_Click(object sender, EventArgs e)
        {
            ShowPage(Uc_Log);
        }

        private void Btn_NavDevice_Click(object sender, EventArgs e)
        {
            ShowPage(Uc_Device);
        }

        private void Btn_CreateMaster_Click(object sender, EventArgs e)
        {
            if (Cmb_ChooseMethod.Text == "网口通信")
            {
                ModbusHelper.Mode = ConnectMode.Tcp;
                tcp.ShowDialog();
            }
            else
            {
                ModbusHelper.Mode = ConnectMode.Serial;
                serial.ShowDialog();
            }

            // 连接成功后开始轮询
            if (ModbusHelper.IsConnected && !DevicePoller.IsRunning)
            {
                DevicePoller.Start(DeviceStore.Devices);
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            // 先停采集再断连接，避免轮询线程拿到已经释放的 master
            DevicePoller.Stop();
            ModbusHelper.Disconnect();

            LogManager.Write(LogType.Operation, "", "断开连接");

            // 采集停了就不会再有读失败来更新状态，这里手动把设备置离线
            foreach (Device device in DeviceStore.Devices)
            {
                device.IsOnline = false;
            }

            AlarmManager.ClearActive();
            Uc_Monitor.RefreshValues();
        }

        private void Timer_Status_Tick(object sender, EventArgs e)
        {
            Lable_ConnStatus.Text = ModbusHelper.IsConnected ? "已连接" : "未连接";

            Lable_LastTime.Text = DevicePoller.LastCollectTime == default
                ? "最近采集：--:--:--"
                : "最近采集：" + DevicePoller.LastCollectTime.ToString("HH:mm:ss");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DevicePoller.Stop();
            ModbusHelper.Disconnect();

            // 记录退出并把队列里剩下的日志写进库，Flush 之后不再接收新日志
            LogManager.Write(LogType.Operation, "", "程序退出");
            LogManager.Flush();
            HistoryManager.Flush();
            AlarmManager.Flush();
        }
    }
}
