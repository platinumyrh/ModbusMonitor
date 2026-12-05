using MyModbusDemo.Entities;
using MyModbusDemo.Models;
using SkiaSharp;

namespace MyModbusDemo
{
    public partial class MonitorPage : UserControl
    {
        private int lastAlarmVersion = -1;
        private int lastStoreVersion = DeviceStore.Version;

        // 数值标签的三种颜色：超上限红、低于下限橙，和实时曲线里上下限虚线同色系
        private static readonly Color HighColor = Color.FromArgb(220, 38, 38);
        private static readonly Color LowColor = Color.FromArgb(234, 88, 12);

        // 离线时和状态标签底色用同一个灰
        private static readonly Color OfflineColor = Color.FromArgb(148, 163, 184);

        // 停用比离线深一档：用户自己停的和设备读不到的要在界面上分得开
        private static readonly Color DisabledColor = Color.FromArgb(100, 116, 139);

        // 新增的设备首轮采集还没读到它，先显示"连接中"
        private static readonly Color ConnectingColor = Color.FromArgb(37, 99, 235);

        // 卡片区：每台设备一张，按点位数量排行；宽度固定，一排放不下时自动换行
        private const int CardWidth = 300;
        private const int RowHeight = 30;

        // 生成的卡片：设备、状态标签、每个点位对应的数值标签；刷新时只改这些标签
        private readonly List<(Device Device, Label Status, List<(DevicePoint Point, Label Value)> Values)> cards =
            new List<(Device Device, Label Status, List<(DevicePoint Point, Label Value)> Values)>();

        // 实时曲线：每个点位留最近 5 分钟的采样，页面自己从内存最新值里取，不查库
        private const int RealtimeSeconds = 300;

        private readonly Dictionary<DevicePoint, List<(DateTime Time, float Value)>> realtime = new Dictionary<DevicePoint, List<(DateTime Time, float Value)>>();

        // 下拉里的一项：同名同单位的点位归成一项，单位相同才能共用一条 Y 轴
        private readonly List<(string Text, string Unit, List<(string DeviceName, DevicePoint Point)> Points)> pointOptions = new List<(string Text, string Unit, List<(string DeviceName, DevicePoint Point)> Points)>();

        private DateTime lastAppendTime;

        // 用户拖动或滚轮改过实时曲线的视图：重画时保留他的范围，点"回位"或双击才恢复跟随
        private bool viewAdjusted;

        public MonitorPage()
        {
            // ScottPlot 按字体名解析会回退到 Segoe UI，中文会画成方框，这里直接给 typeface
            // 必须放在 InitializeComponent 之前：标题字体在控件创建时就解析好了
            ScottPlot.Fonts.DefaultFontStyle = SKTypeface.FromFamilyName("Microsoft YaHei");

            InitializeComponent();

            BuildCards();
            FillPointOptions();
            Cmb_Point.SelectedIndexChanged += Cmb_Point_SelectedIndexChanged;

            // ScottPlot 没有坐标轴变化事件，只能从鼠标动作判断用户动过视图
            Plot_Realtime.MouseMove += (s, e) => { if (e.Button != MouseButtons.None) viewAdjusted = true; };
            Plot_Realtime.MouseWheel += (s, e) => viewAdjusted = true;
            Plot_Realtime.MouseDoubleClick += (s, e) => viewAdjusted = false;

            Timer_Refresh.Start();
        }

        private void Timer_Refresh_Tick(object sender, EventArgs e)
        {
            // 设备管理页增删了设备或点位就重建卡片和下拉
            if (lastStoreVersion != DeviceStore.Version)
            {
                lastStoreVersion = DeviceStore.Version;

                BuildCards();
                FillPointOptions();
            }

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
            foreach ((Device device, Label status, List<(DevicePoint Point, Label Value)> values) in cards)
            {
                SetStatus(status, device);

                foreach ((DevicePoint point, Label label) in values)
                {
                    ShowValue(label, device, point);
                }
            }

            RefreshAlarms();
        }

        // ==================== 设备卡片 ====================

        // 按设备清单生成卡片；设备清单变了就整片重建
        private void BuildCards()
        {
            Panel_Devices.Controls.Clear();
            cards.Clear();

            foreach (Device device in DeviceStore.Snapshot())
            {
                DevicePoint[] points = device.PointSnapshot();

                GroupBox group = new GroupBox
                {
                    Text = device.Name,
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 20, 20),
                    Size = new Size(CardWidth, 42 + points.Length * RowHeight + 12),
                    TabStop = false
                };

                Label status = new Label
                {
                    BackColor = OfflineColor,
                    ForeColor = Color.White,
                    Location = new Point(CardWidth - 104, 18),
                    Size = new Size(92, 24),
                    Text = "离线",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                group.Controls.Add(status);

                List<(DevicePoint Point, Label Value)> values = new List<(DevicePoint Point, Label Value)>();

                for (int i = 0; i < points.Length; i++)
                {
                    DevicePoint point = points[i];

                    group.Controls.Add(new Label
                    {
                        ForeColor = Color.FromArgb(100, 116, 139),
                        Location = new Point(12, 50 + i * RowHeight),
                        Size = new Size(90, 22),
                        Text = point.Name
                    });

                    Label value = new Label
                    {
                        Font = new Font("微软雅黑", 13F, FontStyle.Bold),
                        Location = new Point(108, 48 + i * RowHeight),
                        Size = new Size(180, 28),
                        Text = "-- " + point.Unit,
                        TextAlign = ContentAlignment.MiddleRight
                    };
                    group.Controls.Add(value);

                    values.Add((point, value));
                }

                Panel_Devices.Controls.Add(group);
                cards.Add((device, status, values));
            }
        }

        // ==================== 实时曲线 ====================

        // 下拉里列出去重后的点位名，选中一项就把所有设备里同名同单位的那个点位都画出来
        private void FillPointOptions()
        {
            string selected = Cmb_Point.SelectedIndex >= 0 ? pointOptions[Cmb_Point.SelectedIndex].Text : "";

            pointOptions.Clear();
            Cmb_Point.Items.Clear();

            foreach (Device device in DeviceStore.Snapshot())
            {
                foreach (DevicePoint point in device.PointSnapshot())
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
                // 重建前选中的那一项还在就接着选它，不在了就退回第一项
                int index = Cmb_Point.Items.IndexOf(selected);
                Cmb_Point.SelectedIndex = index < 0 ? 0 : index;
            }
        }

        // 每秒往缓冲里追加一次，返回 true 表示这一轮该重画
        private bool AppendRealtime()
        {
            DateTime now = DateTime.Now;
            if (now - lastAppendTime < TimeSpan.FromSeconds(1)) return false;
            lastAppendTime = now;

            DateTime cutoff = now.AddSeconds(-RealtimeSeconds);

            foreach (Device device in DeviceStore.Snapshot())
            {
                foreach (DevicePoint point in device.PointSnapshot())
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
            // 换了点位，之前拖出来的范围对新图没意义
            viewAdjusted = false;
            DrawRealtime();
        }

        // 回位：丢掉用户拖出来的范围，下一次重画回到数据首尾
        private void Btn_ResetView_Click(object? sender, EventArgs e)
        {
            viewAdjusted = false;
            DrawRealtime();
        }

        private void DrawRealtime()
        {
            if (Cmb_Point.SelectedIndex < 0) return;

            var option = pointOptions[Cmb_Point.SelectedIndex];

            // 重画前把用户拖过的范围存下来，画完原样恢复；否则每秒都被打回默认位置
            ScottPlot.AxisLimits? keep = viewAdjusted ? Plot_Realtime.Plot.Axes.GetLimits() : null;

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
            if (keep != null)
            {
                Plot_Realtime.Plot.Axes.SetLimits(keep.Value);
            }
            else if (last > first)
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

        // 离线、或者这一轮没读到：数值显示 -- 并置灰，不把掉线前的旧值留在界面上
        private static void ShowValue(Label label, Device device, DevicePoint point)
        {
            if (!point.Enabled)
            {
                label.Text = "已停用";
                label.ForeColor = DisabledColor;
                return;
            }

            if (!device.IsOnline || !device.LatestValues.TryGetValue(point, out float value))
            {
                label.Text = "-- " + point.Unit;
                label.ForeColor = OfflineColor;
                return;
            }

            label.Text = point.Type == PointType.Float
                ? value.ToString("0.00") + " " + point.Unit
                : ((ushort)value).ToString() + " " + point.Unit;

            label.ForeColor = ValueColor(point, value);
        }

        // 判定规则和 AlarmManager.GetAlarmType 一致：严格大于上限、严格小于下限
        private static Color ValueColor(DevicePoint point, float value)
        {
            if (point.HighLimit != null && value > point.HighLimit) return HighColor;
            if (point.LowLimit != null && value < point.LowLimit) return LowColor;

            return SystemColors.ControlText;
        }

        private static void SetStatus(Label label, Device device)
        {
            if (!device.Enabled)
            {
                label.Text = "已停用";
                label.BackColor = DisabledColor;
                return;
            }

            if (device.IsNew)
            {
                label.Text = "连接中";
                label.BackColor = ConnectingColor;
                return;
            }

            label.Text = device.IsOnline ? "在线" : "离线";
            label.BackColor = device.IsOnline ? Color.SeaGreen : OfflineColor;
        }
    }
}
