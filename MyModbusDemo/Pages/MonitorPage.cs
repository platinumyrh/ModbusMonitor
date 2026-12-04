using MyModbusDemo.Entities;
using MyModbusDemo.Models;
using SkiaSharp;

namespace MyModbusDemo
{
    public partial class MonitorPage : UserControl
    {
        private int lastAlarmVersion = -1;

        // 实时曲线：每个点位留最近 5 分钟的采样，页面自己从内存最新值里取，不查库
        private const int RealtimeSeconds = 300;

        private readonly Dictionary<DevicePoint, List<(DateTime Time, float Value)>> realtime = new Dictionary<DevicePoint, List<(DateTime Time, float Value)>>();

        // 下拉里的一项：同名同单位的点位归成一项，单位相同才能共用一条 Y 轴
        private readonly List<(string Text, string Unit, List<(string DeviceName, DevicePoint Point)> Points)> pointOptions = new List<(string Text, string Unit, List<(string DeviceName, DevicePoint Point)> Points)>();

        private DateTime lastAppendTime;

        public MonitorPage()
        {
            // ScottPlot 按字体名解析会回退到 Segoe UI，中文会画成方框，这里直接给 typeface
            // 必须放在 InitializeComponent 之前：标题字体在控件创建时就解析好了
            ScottPlot.Fonts.DefaultFontStyle = SKTypeface.FromFamilyName("Microsoft YaHei");

            InitializeComponent();

            FillPointOptions();
            Cmb_Point.SelectedIndexChanged += Cmb_Point_SelectedIndexChanged;

            Timer_Refresh.Start();
        }

        private void Timer_Refresh_Tick(object sender, EventArgs e)
        {
            RefreshValues();

            // 只有真的追加了采样才重画，不然 500ms 一次白画
            if (AppendRealtime())
            {
                DrawRealtime();
            }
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

        // ==================== 实时曲线 ====================

        // 下拉里列出去重后的点位名，选中一项就把所有设备里同名同单位的那个点位都画出来
        private void FillPointOptions()
        {
            foreach (Device device in DeviceStore.Devices)
            {
                foreach (DevicePoint point in device.Points)
                {
                    string text = point.Name + (point.Unit == "" ? "" : "（" + point.Unit + "）");

                    int index = -1;
                    for (int i = 0; i < pointOptions.Count; i++)
                    {
                        if (pointOptions[i].Text == text)
                        {
                            index = i;
                            break;
                        }
                    }

                    if (index < 0)
                    {
                        pointOptions.Add((text, point.Unit, new List<(string DeviceName, DevicePoint Point)> { (device.Name, point) }));
                        Cmb_Point.Items.Add(text);
                    }
                    else
                    {
                        pointOptions[index].Points.Add((device.Name, point));
                    }
                }
            }

            if (Cmb_Point.Items.Count > 0)
            {
                Cmb_Point.SelectedIndex = 0;
            }
        }

        // 每秒往缓冲里追加一次，返回 true 表示这一轮该重画
        private bool AppendRealtime()
        {
            DateTime now = DateTime.Now;
            if (now - lastAppendTime < TimeSpan.FromSeconds(1)) return false;
            lastAppendTime = now;

            DateTime cutoff = now.AddSeconds(-RealtimeSeconds);

            foreach (Device device in DeviceStore.Devices)
            {
                foreach (DevicePoint point in device.Points)
                {
                    if (!realtime.TryGetValue(point, out var samples))
                    {
                        samples = new List<(DateTime Time, float Value)>();
                        realtime[point] = samples;
                    }

                    // 离线或这一轮没读到就不追加，否则图上看起来还在采集
                    if (device.IsOnline && device.LatestValues.TryGetValue(point, out float value))
                    {
                        samples.Add((now, value));
                    }

                    while (samples.Count > 0 && samples[0].Time < cutoff)
                    {
                        samples.RemoveAt(0);
                    }
                }
            }

            return true;
        }

        private void Cmb_Point_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DrawRealtime();
        }

        private void DrawRealtime()
        {
            if (Cmb_Point.SelectedIndex < 0) return;

            var option = pointOptions[Cmb_Point.SelectedIndex];

            Plot_Realtime.Plot.Clear();

            DateTime first = DateTime.MaxValue;
            DateTime last = DateTime.MinValue;
            int drawn = 0;

            foreach ((string deviceName, DevicePoint point) in option.Points)
            {
                if (!realtime.TryGetValue(point, out var samples) || samples.Count == 0) continue;

                double[] xs = new double[samples.Count];
                double[] ys = new double[samples.Count];

                for (int i = 0; i < samples.Count; i++)
                {
                    xs[i] = samples[i].Time.ToOADate();
                    ys[i] = samples[i].Value;
                }

                var line = Plot_Realtime.Plot.Add.ScatterLine(xs, ys);
                line.LegendText = deviceName + " · " + point.Name;
                drawn++;

                if (samples[0].Time < first) first = samples[0].Time;
                if (samples[samples.Count - 1].Time > last) last = samples[samples.Count - 1].Time;
            }

            if (drawn == 0)
            {
                Plot_Realtime.Plot.Title("暂无实时数据");
                Plot_Realtime.Refresh();
                return;
            }

            // 只有一台设备有这个点位时才画上下限；多条线阈值各不相同，画出来会乱
            if (option.Points.Count == 1)
            {
                DevicePoint point = option.Points[0].Point;

                if (point.HighLimit != null)
                {
                    var high = Plot_Realtime.Plot.Add.HorizontalLine(point.HighLimit.Value, 1, ScottPlot.Colors.Red, ScottPlot.LinePattern.Dashed);
                    high.LegendText = "上限 " + point.HighLimit.Value;
                }

                if (point.LowLimit != null)
                {
                    var low = Plot_Realtime.Plot.Add.HorizontalLine(point.LowLimit.Value, 1, ScottPlot.Colors.Orange, ScottPlot.LinePattern.Dashed);
                    low.LegendText = "下限 " + point.LowLimit.Value;
                }
            }

            Plot_Realtime.Plot.Axes.DateTimeTicksBottom();

            // 坐标轴只画到有数据的范围，缓冲攒满 5 分钟后窗口自然跟着往前滑
            if (last > first)
            {
                Plot_Realtime.Plot.Axes.SetLimitsX(first.ToOADate(), last.ToOADate());
            }
            else
            {
                Plot_Realtime.Plot.Axes.AutoScaleX();
            }

            Plot_Realtime.Plot.Title(option.Text);
            Plot_Realtime.Plot.YLabel(option.Unit);
            Plot_Realtime.Plot.ShowLegend();
            Plot_Realtime.Refresh();
        }

        // ==================== 报警列表 ====================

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
