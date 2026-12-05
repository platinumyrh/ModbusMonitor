using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;
using SkiaSharp;

namespace MyModbusDemo
{
    public partial class CurvePage : UserControl
    {
        private readonly System.Windows.Forms.Timer refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };

        // 列表第 i 项对应 points[i]，标题在 titles[i]
        private readonly List<DevicePoint> points = new List<DevicePoint>();
        private readonly List<string> titles = new List<string>();

        // 增量查询用：已经取回来的采样、上次查到的时间点、这些采样对应的勾选组合
        private readonly List<HistoryData> cache = new List<HistoryData>();
        private DateTime lastQueryTime;
        private string cacheKey = "";

        // 同一时间只放一个查询出去；查询途中又有新请求就记下来，等这次回来补查一次
        private bool querying;
        private bool reloadPending;

        // 设备清单的版本号，变了就重建勾选列表
        private int lastStoreVersion = DeviceStore.Version;

        // 重建列表期间逐个恢复勾选会触发 ItemCheck，这个标志用来屏蔽那期间的校验和重查
        private bool rebuilding;

        // 用户拖动或滚轮改过视图：重画时保留他的范围，不再套数据首尾；点"回位"或双击才恢复跟随
        private bool viewAdjusted;

        // 相邻两次采样隔超过这么久就当中间断过：正常 10 秒存一次，一轮采集最多再拖一两秒
        private const int GapSeconds = 25;

        public CurvePage()
        {
            // ScottPlot 按字体名解析会回退到 Segoe UI，中文会画成方框，这里直接给 typeface
            // 必须放在 InitializeComponent 之前：标题字体在控件创建时就解析好了
            ScottPlot.Fonts.DefaultFontStyle = SKTypeface.FromFamilyName("Microsoft YaHei");

            InitializeComponent();

            // Y 轴刻度至少隔 60 像素一个，图窄了也不会密密麻麻；刻度文字放大一档
            Plot_Curve.Plot.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericAutomatic { MinimumTickSpacing = 60 };
            Plot_Curve.Plot.Axes.Left.TickLabelStyle.FontSize = 14;

            FillPoints();

            Clb_Points.ItemCheck += Clb_Points_ItemCheck;
            VisibleChanged += CurvePage_VisibleChanged;
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();

            // ScottPlot 没有坐标轴变化事件，只能从鼠标动作判断用户动过视图
            Plot_Curve.MouseMove += (s, e) => { if (e.Button != MouseButtons.None) viewAdjusted = true; };
            Plot_Curve.MouseWheel += (s, e) => viewAdjusted = true;
            Plot_Curve.MouseDoubleClick += (s, e) => viewAdjusted = false;
        }

        // 重建勾选列表：设备清单变了、或者开关切换时跑；之前勾选的点位按 Id 放回原位
        private void FillPoints()
        {
            HashSet<int> checkedIds = new HashSet<int>();
            for (int i = 0; i < points.Count; i++)
            {
                if (Clb_Points.GetItemChecked(i)) checkedIds.Add(points[i].Id);
            }

            rebuilding = true;

            points.Clear();
            titles.Clear();
            Clb_Points.Items.Clear();

            foreach (Device device in DeviceStore.Snapshot())
            {
                foreach (DevicePoint point in device.PointSnapshot())
                {
                    AddPoint(device.Name, point);
                }
            }

            if (Chk_ShowDeleted.Checked)
            {
                foreach ((string deviceName, DevicePoint point) in DeviceConfigService.LoadDeletedPoints())
                {
                    AddPoint(deviceName, point);
                }
            }

            for (int i = 0; i < points.Count; i++)
            {
                if (checkedIds.Contains(points[i].Id)) Clb_Points.SetItemChecked(i, true);
            }

            // 第一次打开没勾过任何点位时默认勾第一个，页面一打开就有图
            if (checkedIds.Count == 0 && Clb_Points.Items.Count > 0)
            {
                Clb_Points.SetItemChecked(0, true);
            }

            rebuilding = false;
        }

        private void AddPoint(string deviceName, DevicePoint point)
        {
            points.Add(point);
            titles.Add(deviceName + " · " + point.Name
                + (point.Unit == "" ? "" : "（" + point.Unit + "）")
                + (point.IsDeleted ? "（已删除）" : ""));
            Clb_Points.Items.Add(titles[titles.Count - 1]);
        }

        private void Chk_ShowDeleted_CheckedChanged(object? sender, EventArgs e)
        {
            FillPoints();
            BeginReload();
        }

        // 回位：丢掉用户拖出来的范围，下一次重画回到数据首尾
        private void Btn_ResetView_Click(object? sender, EventArgs e)
        {
            viewAdjusted = false;
            BeginReload();
        }

        private void Clb_Points_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (rebuilding) return;

            if (e.NewValue == CheckState.Checked)
            {
                string unit = points[e.Index].Unit;

                for (int i = 0; i < points.Count; i++)
                {
                    if (i == e.Index || !Clb_Points.GetItemChecked(i)) continue;

                    // 单位不同的线不能共用一条 Y 轴，拦下来
                    if (points[i].Unit != unit)
                    {
                        e.NewValue = CheckState.Unchecked;
                        MessageBox.Show("只能同时勾选相同单位的点位。\n已选单位：" + points[i].Unit + "，这个点位是：" + unit);
                        return;
                    }
                }
            }

            // ItemCheck 触发时勾选状态还没生效，等它生效完再重画
            if (IsHandleCreated)
            {
                BeginInvoke(new Action(BeginReload));
            }
        }

        private void CurvePage_VisibleChanged(object? sender, EventArgs e)
        {
            if (Visible) BeginReload();
        }

        private void RefreshTimer_Tick(object? sender, EventArgs e)
        {
            if (Visible) BeginReload();
        }

        // 事件入口：await 之后的代码仍在 UI 线程上跑，控件照常能改
        private async void BeginReload()
        {
            await ReloadAsync();
        }

        private async Task ReloadAsync()
        {
            if (querying)
            {
                reloadPending = true;
                return;
            }

            querying = true;
            try
            {
                do
                {
                    reloadPending = false;
                    await ReloadCoreAsync();
                }
                while (reloadPending);
            }
            finally
            {
                querying = false;
            }
        }

        // 查最近 1 小时的采样并重画
        private async Task ReloadCoreAsync()
        {
            // 设备管理页增删了设备或点位，列表和标题得跟着重建
            if (lastStoreVersion != DeviceStore.Version)
            {
                lastStoreVersion = DeviceStore.Version;
                FillPoints();
            }

            List<DevicePoint> selected = new List<DevicePoint>();
            List<string> selectedTitles = new List<string>();
            List<int> ids = new List<int>();

            for (int i = 0; i < points.Count; i++)
            {
                if (!Clb_Points.GetItemChecked(i)) continue;

                selected.Add(points[i]);
                selectedTitles.Add(titles[i]);
                ids.Add(points[i].Id);
            }

            if (selected.Count == 0)
            {
                ShowMessage("请在左侧勾选要查看的点位");
                return;
            }

            DateTime end = DateTime.Now;
            DateTime start = end.AddHours(-1);

            // 勾选组合变了就丢掉缓存重新全量查，否则只查上次之后新增的行
            string key = string.Join(",", ids);
            bool fullLoad = key != cacheKey;

            if (fullLoad)
            {
                cache.Clear();
                cacheKey = key;

                // 换了一组点位，之前拖出来的范围对新图没意义
                viewAdjusted = false;
            }

            try
            {
                List<HistoryData> fresh = await HistoryService.QueryAsync(ids, fullLoad ? start : lastQueryTime, end);

                foreach (HistoryData sample in fresh)
                {
                    // 同一个时间点的行上次已经全取回来了，别重复进缓存
                    if (!fullLoad && sample.CollectTime <= lastQueryTime) continue;

                    cache.Add(sample);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("查询历史数据失败：" + ex.Message);
                return;
            }

            if (cache.Count > 0)
            {
                lastQueryTime = cache[cache.Count - 1].CollectTime;
            }

            // 滑出 1 小时窗口的旧点丢掉
            while (cache.Count > 0 && cache[0].CollectTime < start)
            {
                cache.RemoveAt(0);
            }

            // 重画前把用户拖过的范围存下来，画完原样恢复；否则每 5 秒就被打回默认位置
            ScottPlot.AxisLimits? keep = viewAdjusted ? Plot_Curve.Plot.Axes.GetLimits() : null;

            Plot_Curve.Plot.Clear();

            int drawn = 0;
            for (int i = 0; i < selected.Count; i++)
            {
                int pointId = selected[i].Id;

                // 中间断过的地方拆成多段，段与段之间不连线：库里那段时间本来就没有采样
                List<List<double>> segmentsX = new List<List<double>>();
                List<List<double>> segmentsY = new List<List<double>>();

                DateTime lastTime = DateTime.MinValue;

                foreach (HistoryData sample in cache)
                {
                    if (sample.PointId != pointId) continue;

                    // 相邻两次采样隔得比正常间隔久得多，说明中间断过，从这里另起一段
                    if (segmentsX.Count == 0 || (sample.CollectTime - lastTime).TotalSeconds > GapSeconds)
                    {
                        segmentsX.Add(new List<double>());
                        segmentsY.Add(new List<double>());
                    }

                    lastTime = sample.CollectTime;

                    segmentsX[segmentsX.Count - 1].Add(sample.CollectTime.ToOADate());
                    segmentsY[segmentsY.Count - 1].Add(sample.Value);
                }

                // 一个点位固定一个颜色：拆出来的各段都传同一个，否则每段各拿一个调色板颜色
                ScottPlot.Color color = Plot_Curve.Plot.Add.GetNextColor();

                for (int s = 0; s < segmentsX.Count; s++)
                {
                    var line = Plot_Curve.Plot.Add.ScatterLine(ToStepX(segmentsX[s]), ToStepY(segmentsY[s]), color);

                    // 只有第一段带图例，否则同一个点位会在图例里出现多次
                    if (s == 0) line.LegendText = selectedTitles[i];

                    drawn++;
                }
            }

            if (drawn == 0)
            {
                ShowMessage("最近 1 小时没有采样数据");
                return;
            }

            // 只选一个点位时把报警上下限画出来；多条线时阈值各不相同，画出来会乱
            if (selected.Count == 1)
            {
                DevicePoint point = selected[0];

                if (point.HighLimit != null)
                {
                    var high = Plot_Curve.Plot.Add.HorizontalLine(point.HighLimit.Value, 1, ScottPlot.Colors.Red, ScottPlot.LinePattern.Dashed);
                    high.LegendText = "上限 " + point.HighLimit.Value;
                }

                if (point.LowLimit != null)
                {
                    var low = Plot_Curve.Plot.Add.HorizontalLine(point.LowLimit.Value, 1, ScottPlot.Colors.Orange, ScottPlot.LinePattern.Dashed);
                    low.LegendText = "下限 " + point.LowLimit.Value;
                }
            }

            Plot_Curve.Plot.Axes.DateTimeTicksBottom();

            // 查的还是最近 1 小时，但坐标轴只画到有数据的范围，数据攒多了自然铺满
            DateTime first = cache[0].CollectTime;
            DateTime last = cache[cache.Count - 1].CollectTime;

            if (keep != null)
            {
                Plot_Curve.Plot.Axes.SetLimits(keep.Value);
            }
            else if (last > first)
            {
                Plot_Curve.Plot.Axes.SetLimitsX(first.ToOADate(), last.ToOADate());
            }
            else
            {
                // 只有一个时间点时范围为零，交给 ScottPlot 自己撑开
                Plot_Curve.Plot.Axes.AutoScaleX();
            }

            Plot_Curve.Plot.Title(selected.Count == 1 ? selectedTitles[0] : "同单位点位对比");
            Plot_Curve.Plot.YLabel(selected[0].Unit);
            Plot_Curve.Plot.ShowLegend();
            Plot_Curve.Refresh();
        }

        // 阶梯线：每个采样点后面补一个"值不变、时间挪到下一个点"的点，
        // 连起来表达"这个值保持到下一次采样"，中间不画没采过的值
        private static double[] ToStepX(List<double> xs)
        {
            double[] result = new double[xs.Count * 2 - 1];

            for (int i = 0; i < xs.Count; i++)
            {
                result[i * 2] = xs[i];
                if (i < xs.Count - 1) result[i * 2 + 1] = xs[i + 1];
            }

            return result;
        }

        private static double[] ToStepY(List<double> ys)
        {
            double[] result = new double[ys.Count * 2 - 1];

            for (int i = 0; i < ys.Count; i++)
            {
                result[i * 2] = ys[i];
                if (i < ys.Count - 1) result[i * 2 + 1] = ys[i];
            }

            return result;
        }

        private void ShowMessage(string message)
        {
            Plot_Curve.Plot.Clear();
            Plot_Curve.Plot.Title(message);
            Plot_Curve.Refresh();
        }
    }
}
