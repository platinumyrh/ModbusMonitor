using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form_AddPoint : Form
    {
        private readonly Device device;

        public Form_AddPoint(Device device)
        {
            InitializeComponent();

            this.device = device;

            Cmb_Type.SelectedItem = "Int";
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
                DeviceStore.AddPoint(device, name, (ushort)address,
                    Cmb_Type.SelectedItem?.ToString() == "Float" ? PointType.Float : PointType.Int,
                    Chk_HighFirst.Checked, Txt_Unit.Text.Trim(), high, low);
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
