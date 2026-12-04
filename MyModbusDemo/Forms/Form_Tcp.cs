namespace MyModbusDemo
{
    public partial class Form_Tcp : Form
    {
        public Form_Tcp()
        {
            InitializeComponent();

            Txt_Ip.Text = ModbusHelper.IpAddress;
            Txt_Port.Text = ModbusHelper.Port.ToString();
        }

        private void Btn_CreateMaster_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Txt_Port.Text, out int port))
            {
                MessageBox.Show("端口号不正确");
                return;
            }

            ModbusHelper.IpAddress = Txt_Ip.Text;
            ModbusHelper.Port = port;

            try
            {
                ModbusHelper.Connect(ModbusHelper.IpAddress, ModbusHelper.Port);
                MessageBox.Show("连接成功");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
