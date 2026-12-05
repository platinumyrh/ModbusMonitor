using MyModbusDemo.Data;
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

            CloseOrphanAlarms();

            Timer_Status.Start();
        }

        // 上次运行没等到解除的报警，进程重启后内存里已经没有它们了，启动时统一补上结束时间
        private static void CloseOrphanAlarms()
        {
            try
            {
                int orphans = AlarmService.CloseOrphans();
                if (orphans > 0)
                {
                    LogManager.Write(LogType.Alarm, "", "上次运行遗留 " + orphans + " 条活动报警，已按结束处理");
                }
            }
            catch (Exception ex)
            {
                LogManager.Write(LogType.Alarm, "", "清理遗留报警失败：" + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        // 六个页面叠在同一个位置，同一时间只显示一个
        private void ShowPage(UserControl page)
        {
            Uc_Monitor.Visible = page == Uc_Monitor;
            Uc_Curve.Visible = page == Uc_Curve;
            Uc_Alarm.Visible = page == Uc_Alarm;
            Uc_Log.Visible = page == Uc_Log;
            Uc_Device.Visible = page == Uc_Device;
            Uc_User.Visible = page == Uc_User;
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
            // 设备管理只给管理员：非管理员点导航栏只弹提示，页面不切过去
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("没有权限访问设备管理页面");
                return;
            }

            ShowPage(Uc_Device);
        }

        private void Btn_NavUser_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("没有权限访问用户管理页面");
                return;
            }

            ShowPage(Uc_User);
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

            // 连接成功后开始轮询，并记下用户要保持连接：之后掉线由采集线程自动重连
            if (ModbusHelper.IsConnected)
            {
                ModbusHelper.WantConnected = true;
                ModbusHelper.ReconnectAttempts = 0;

                if (!DevicePoller.IsRunning)
                {
                    DevicePoller.Start();
                }
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            // 主动断开：先把重连意图清掉，采集线程就不会再自己连回去
            ModbusHelper.WantConnected = false;
            ModbusHelper.ReconnectAttempts = 0;

            // 先停采集再断连接，避免轮询线程拿到已经释放的 master
            DevicePoller.Stop();
            ModbusHelper.Disconnect();

            LogManager.Write(LogType.Operation, "", "断开连接");

            // 采集停了就不会再有读失败来更新状态，这里手动把设备置离线
            foreach (Device device in DeviceStore.Snapshot())
            {
                device.IsOnline = false;
            }

            AlarmManager.ClearActive();
            Uc_Monitor.RefreshValues();
        }

        private void Timer_Status_Tick(object sender, EventArgs e)
        {
            if (ModbusHelper.IsConnected)
            {
                Lable_ConnStatus.Text = "已连接";
            }
            else if (ModbusHelper.WantConnected)
            {
                Lable_ConnStatus.Text = "重连中…（已试 " + ModbusHelper.ReconnectAttempts + " 次）";
            }
            else
            {
                Lable_ConnStatus.Text = "未连接";
            }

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
