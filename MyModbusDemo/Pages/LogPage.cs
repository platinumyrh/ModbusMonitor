using System.Text;
using MyModbusDemo.Data;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class LogPage : UserControl
    {
        // 用户手动改过结束时间后，就不再自动跟随当前时间
        private bool endPinned;
        private bool updatingEnd;
        private readonly System.Windows.Forms.Timer endTimer = new System.Windows.Forms.Timer { Interval = 1000 };

        public LogPage()
        {
            InitializeComponent();

            // 默认查今天
            Dtp_Start.Value = DateTime.Today;
            RefreshEndTime();

            Dtp_End.ValueChanged += Dtp_End_ValueChanged;
            endTimer.Tick += EndTimer_Tick;
            endTimer.Start();

            Btn_SearchLog.Click += Btn_SearchLog_Click;
            Btn_ExportLog.Click += Btn_ExportLog_Click;

            FillDevices();

            // 设备清单可能在别的页面被增删过，每次打开这个页面重新列一遍
            VisibleChanged += (s, e) => { if (Visible) FillDevices(); };
        }

        // 设备下拉：全部设备 + 现有设备；之前选中的还在就接着选它
        private void FillDevices()
        {
            string selected = Cmb_Device.SelectedItem?.ToString() ?? "";

            Cmb_Device.Items.Clear();
            Cmb_Device.Items.Add("全部设备");

            foreach (Device device in DeviceStore.Snapshot())
            {
                Cmb_Device.Items.Add(device.Name);
            }

            int index = Cmb_Device.Items.IndexOf(selected);
            Cmb_Device.SelectedIndex = index < 0 ? 0 : index;
        }

        // 页面可见时每秒看一眼，分钟变了才刷新显示，避免和用户正在选的时间打架
        private void EndTimer_Tick(object? sender, EventArgs e)
        {
            if (!Visible || endPinned) return;

            RefreshEndTime();
        }

        private void RefreshEndTime()
        {
            DateTime now = DateTime.Now;
            if (Dtp_End.Value.Date == now.Date && Dtp_End.Value.Hour == now.Hour && Dtp_End.Value.Minute == now.Minute) return;

            // 自己改的值不算用户操作，否则会被当成"用户手动选过"
            updatingEnd = true;
            Dtp_End.Value = now;
            updatingEnd = false;
        }

        private void Dtp_End_ValueChanged(object? sender, EventArgs e)
        {
            if (!updatingEnd) endPinned = true;
        }

        private async void Btn_SearchLog_Click(object? sender, EventArgs e)
        {
            // 下拉顺序是 全部、报警、通讯、操作，枚举 0/1/2 正好是后三项
            LogType? type = Cmb_LogType.SelectedIndex <= 0 ? null : (LogType)(Cmb_LogType.SelectedIndex - 1);

            // 第一项是"全部设备"，选它就不按设备过滤
            string? deviceName = Cmb_Device.SelectedIndex <= 0 ? null : Cmb_Device.SelectedItem?.ToString();

            // 没手动选过结束时间就查到现在为止
            DateTime end = endPinned ? Dtp_End.Value : DateTime.Now;

            // 结束时间只精确到分钟，这里补满这一分钟
            end = new DateTime(end.Year, end.Month, end.Day, end.Hour, end.Minute, 59);

            try
            {
                // await 之后的代码仍回到 UI 线程，表格照常能填
                List<LogEntry> entries = await LogService.QueryAsync(type, Dtp_Start.Value, end, deviceName);

                Dgv_Log.Rows.Clear();
                foreach (LogEntry entry in entries)
                {
                    Dgv_Log.Rows.Add(entry.LogTime.ToString("yyyy-MM-dd HH:mm:ss"), TypeText(entry.LogType), entry.DeviceName, entry.Content);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("查询日志失败：" + ex.Message);
            }
        }

        private static string TypeText(LogType type)
        {
            switch (type)
            {
                case LogType.Alarm: return "报警";
                case LogType.Comm: return "通讯";
                default: return "操作";
            }
        }

        private void Btn_ExportLog_Click(object? sender, EventArgs e)
        {
            if (Dgv_Log.Rows.Count == 0)
            {
                MessageBox.Show("没有可导出的日志");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV 文件|*.csv",
                FileName = "日志_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("时间,类型,设备,日志内容");

            foreach (DataGridViewRow row in Dgv_Log.Rows)
            {
                csv.AppendLine(string.Join(",", Quote(row.Cells[0].Value), Quote(row.Cells[1].Value), Quote(row.Cells[2].Value), Quote(row.Cells[3].Value)));
            }

            // 带 BOM 的 UTF-8，Excel 打开中文不乱码
            File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
        }

        // 内容里有逗号或引号时必须包起来，引号本身要写两遍
        private static string Quote(object? value)
        {
            string text = value?.ToString() ?? "";
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
