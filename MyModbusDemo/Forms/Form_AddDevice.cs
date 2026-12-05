using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form_AddDevice : Form
    {
        public Form_AddDevice()
        {
            InitializeComponent();
        }

        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            string name = Txt_Name.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("设备名不能为空");
                return;
            }

            List<DevicePointConfig> points = new List<DevicePointConfig>();

            foreach (DataGridViewRow row in Dgv_Points.Rows)
            {
                // 末尾那行空行是留给用户加新行的，跳过
                if (row.IsNewRow) continue;

                string pointName = CellText(row, "Col_PointName");
                if (pointName == "")
                {
                    MessageBox.Show("点位名不能为空");
                    return;
                }

                if (!int.TryParse(CellText(row, "Col_PointAddress"), out int address) || address < 0 || address > 65535)
                {
                    MessageBox.Show("点位“" + pointName + "”的地址要填 0~65535 的整数");
                    return;
                }

                if (!TryReadLimit(CellText(row, "Col_PointHigh"), out float? high)
                    || !TryReadLimit(CellText(row, "Col_PointLow"), out float? low))
                {
                    MessageBox.Show("点位“" + pointName + "”的上下限要填数字，不判这个方向就留空");
                    return;
                }

                points.Add(new DevicePointConfig
                {
                    Name = pointName,
                    Address = address,
                    Type = CellText(row, "Col_PointType") == "Float" ? PointType.Float : PointType.Int,
                    HighWordFirst = row.Cells["Col_PointHighFirst"].Value is bool highFirst && highFirst,
                    Unit = CellText(row, "Col_PointUnit"),
                    HighLimit = high,
                    LowLimit = low
                });
            }

            try
            {
                DeviceStore.Add(name, (byte)Nud_Slave.Value, points);
            }
            catch (Exception ex)
            {
                MessageBox.Show("添加失败：" + ex.Message);
                return;
            }

            this.Close();
        }

        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private static string CellText(DataGridViewRow row, string columnName)
        {
            return (row.Cells[columnName].Value?.ToString() ?? "").Trim();
        }

        // 留空表示这个方向不判阈值
        private static bool TryReadLimit(string text, out float? limit)
        {
            limit = null;

            if (text == "") return true;

            if (!float.TryParse(text, out float value)) return false;

            limit = value;
            return true;
        }
    }
}
