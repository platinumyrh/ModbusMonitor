using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form_EditDevice : Form
    {
        private readonly Device device;

        public Form_EditDevice(Device device)
        {
            InitializeComponent();

            this.device = device;

            Txt_Name.Text = device.Name;
            Nud_Slave.Value = device.SlaveId;
        }

        private void Btn_Ok_Click(object sender, EventArgs e)
        {
            string name = Txt_Name.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("设备名不能为空");
                return;
            }

            try
            {
                DeviceStore.Update(device, name, (byte)Nud_Slave.Value);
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
    }
}
