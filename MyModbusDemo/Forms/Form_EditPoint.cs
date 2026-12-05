using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form_EditPoint : Form
    {
        private readonly Device device;
        private readonly DevicePoint point;

        public Form_EditPoint(Device device, DevicePoint point)
        {
            InitializeComponent();

            this.device = device;
            this.point = point;

            Txt_Name.Text = point.Name;
            Txt_Address.Text = point.Address.ToString();
            Cmb_Type.SelectedItem = point.Type.ToString();
            Txt_Unit.Text = point.Unit;
            Txt_High.Text = point.HighLimit?.ToString() ?? "";
            Txt_Low.Text = point.LowLimit?.ToString() ?? "";
            Chk_HighFirst.Checked = point.HighWordFirst;
        }

        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            string name = Txt_Name.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("点位名不能为空");
                return;
            }

            if (!int.TryParse(Txt_Address.Text.Trim(), out int address) || address < 0 || address > 65535)
            {
                MessageBox.Show("地址要填 0~65535 的整数");
                return;
            }

            // 留空表示这个方向不判阈值
            if (!TryReadLimit(Txt_High.Text.Trim(), out float? high) || !TryReadLimit(Txt_Low.Text.Trim(), out float? low))
            {
                MessageBox.Show("上下限要填数字，不判这个方向就留空");
                return;
            }

            try
            {
                DeviceStore.UpdatePoint(device, point, name, (ushort)address,
                    Cmb_Type.SelectedItem?.ToString() == "Float" ? PointType.Float : PointType.Int,
                    Chk_HighFirst.Checked, Txt_Unit.Text.Trim(), high, low);
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失败：" + ex.Message);
                return;
            }

            this.Close();
        }

        private void Btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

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
