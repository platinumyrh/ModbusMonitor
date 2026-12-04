using System.IO.Ports;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form_Serial : Form
    {
        public Form_Serial()
        {
            InitializeComponent();

            Cmb_PortName.Items.AddRange(SerialPort.GetPortNames());
            Cmb_PortName.Text = ModbusHelper.SerialPortName;
            Cmb_BaudRate.Text = ModbusHelper.BaudRate.ToString();
            Cmb_DataBits.Text = ModbusHelper.DataBits.ToString();
            Cmb_StopBits.Text = ModbusHelper.SerialStopBits == StopBits.OnePointFive
                ? "1.5"
                : ((int)ModbusHelper.SerialStopBits).ToString();
        }

        private void Btn_CreateMaster_Click(object sender, EventArgs e)
        {
            if (Cmb_PortName.Text == "")
            {
                MessageBox.Show("请先选择串口号");
                return;
            }

            ModbusHelper.SerialPortName = Cmb_PortName.Text;
            ModbusHelper.BaudRate = int.Parse(Cmb_BaudRate.Text);
            ModbusHelper.DataBits = int.Parse(Cmb_DataBits.Text);

            switch (Cmb_StopBits.Text)
            {
                case "1.5": ModbusHelper.SerialStopBits = StopBits.OnePointFive; break;
                case "2": ModbusHelper.SerialStopBits = StopBits.Two; break;
                default: ModbusHelper.SerialStopBits = StopBits.One; break;
            }

            try
            {
                ModbusHelper.ConnectSerial();
                LogManager.Write(LogType.Operation, "", "连接成功：串口 " + ModbusHelper.SerialPortName + " " + ModbusHelper.BaudRate);
                MessageBox.Show("连接成功");
                this.Close();
            }
            catch (Exception ex)
            {
                LogManager.Write(LogType.Comm, "", "连接失败：" + ex.Message);
                MessageBox.Show(ex.Message);
            }
        }
    }
}
