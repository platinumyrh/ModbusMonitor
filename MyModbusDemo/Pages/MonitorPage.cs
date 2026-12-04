namespace MyModbusDemo
{
    public partial class MonitorPage : UserControl
    {
        private int lastAlarmVersion = -1;

        public MonitorPage()
        {
            InitializeComponent();

            Timer_Refresh.Start();
        }

        private void Timer_Refresh_Tick(object sender, EventArgs e)
        {
            RefreshValues();
        }

        // 界面定时从内存最新值里取数据，和采集线程解耦；断开连接时主窗体也会手动调一次
        public void RefreshValues()
        {
            if (DeviceStore.Devices.Count < 3) return;

            Device pump1 = DeviceStore.Devices[0];
            Device pump2 = DeviceStore.Devices[1];
            Device tank = DeviceStore.Devices[2];

            ShowPump(pump1, Lable_Pump1Status, Lable_P1_PressureValue, Lable_P1_FlowValue, Lable_P1_TempValue, Lable_P1_SpeedValue);
            ShowPump(pump2, Lable_Pump2Status, Lable_P2_PressureValue, Lable_P2_FlowValue, Lable_P2_TempValue, Lable_P2_SpeedValue);

            SetStatus(Lable_TankStatus, tank.IsOnline);
            Lable_Tank_LevelValue.Text = FormatValue(tank, tank.Points[0]);
            Lable_Tank_TempValue.Text = FormatValue(tank, tank.Points[1]);

            RefreshAlarms();
        }

        // 报警列表只在采集线程改动过（版本号变化）时才重画
        private void RefreshAlarms()
        {
            if (lastAlarmVersion == AlarmManager.Version) return;
            lastAlarmVersion = AlarmManager.Version;

            List<AlarmRecord> alarms = AlarmManager.GetActiveAlarms();

            Lable_AlarmCount.Text = "活动报警：" + alarms.Count;

            Dgv_Alarm.Rows.Clear();

            foreach (AlarmRecord alarm in alarms)
            {
                string content = alarm.Type == AlarmType.High
                    ? "超上限（" + alarm.TriggerValue.ToString("0.##") + " > " + alarm.LimitValue.ToString("0.##") + "）"
                    : "低于下限（" + alarm.TriggerValue.ToString("0.##") + " < " + alarm.LimitValue.ToString("0.##") + "）";

                Dgv_Alarm.Rows.Add(alarm.StartTime.ToString("HH:mm:ss"), alarm.DeviceName, alarm.PointName, content, "活动");
            }
        }

        private static void ShowPump(Device device, Label status, Label pressure, Label flow, Label temp, Label speed)
        {
            SetStatus(status, device.IsOnline);

            pressure.Text = FormatValue(device, device.Points[0]);
            flow.Text = FormatValue(device, device.Points[1]);
            temp.Text = FormatValue(device, device.Points[2]);
            speed.Text = FormatValue(device, device.Points[3]);
        }

        private static string FormatValue(Device device, DevicePoint point)
        {
            if (!device.LatestValues.TryGetValue(point, out float value))
            {
                return "-- " + point.Unit;
            }

            if (point.Type == PointType.Float)
            {
                return value.ToString("0.00") + " " + point.Unit;
            }

            return ((ushort)value).ToString() + " " + point.Unit;
        }

        private static void SetStatus(Label label, bool online)
        {
            label.Text = online ? "在线" : "离线";
            label.BackColor = online ? Color.SeaGreen : Color.FromArgb(148, 163, 184);
        }
    }
}
