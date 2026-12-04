using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class Form1 : Form
    {
        Form_Serial serial = new Form_Serial();
        Form_Tcp tcp = new Form_Tcp();

        List<Device> devices = new List<Device>();

        public Form1()
        {
            InitializeComponent();

            // Device1：Pal 里的整数从站（协议地址 0~8）
            Device device1 = new Device(ModbusHelper.Channel) { Name = "Device1", SlaveId = 1 };
            for (int i = 0; i < 9; i++)
            {
                device1.Points.Add(new DevicePoint
                {
                    Name = "整数" + (i + 1),
                    Address = (ushort)i
                });
            }

            // Device2：Pal 里的浮点从站，浮点从协议地址 6 开始，CDAB 字序
            Device device2 = new Device(ModbusHelper.Channel) { Name = "Device2", SlaveId = 2 };
            for (int i = 0; i < 3; i++)
            {
                device2.Points.Add(new DevicePoint
                {
                    Name = "浮点" + (i + 1),
                    Address = (ushort)(i * 2),
                    Type = PointType.Float,
                    HighWordFirst = false
                });
            }

            devices.Add(device1);
            devices.Add(device2);

            Cmb_ChooseDevice.DisplayMember = "Name";
            Cmb_ChooseDevice.DataSource = devices;
        }

        private void Btn_CreateMaster_Click(object sender, EventArgs e)
        {
            if (Cmb_ChooseMethod.Text == "网口通信")
            {
                ModbusHelper.Mode = ConnectMode.Tcp;
                tcp.ShowDialog();
            }
            else
            {
                ModbusHelper.Mode = ConnectMode.Serial;
                serial.ShowDialog();
            }

            Lable_ConnStatus.Text = ModbusHelper.IsConnected ? "已连接" : "未连接";
        }

        private void Cmb_ChooseMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // 换设备时把该设备的点位铺到表格里，读到的值先清空
        private void Cmb_ChooseDevice_SelectedIndexChanged(object sender, EventArgs e)
        {
            Device? device = Cmb_ChooseDevice.SelectedItem as Device;
            if (device == null) return;

            FillGrid(device, null);
        }

        private void Btn_ReadDevice_Click(object sender, EventArgs e)
        {
            Device? device = Cmb_ChooseDevice.SelectedItem as Device;
            if (device == null)
            {
                MessageBox.Show("请先选择设备");
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    List<string> values = new List<string>();

                    foreach (DevicePoint point in device.Points)
                    {
                        float value = device.ReadPoint(point);

                        if (point.Type == PointType.Float)
                        {
                            values.Add(value.ToString("0.###"));
                        }
                        else
                        {
                            values.Add(((ushort)value).ToString());
                        }
                    }

                    this.Invoke(new Action(() =>
                    {
                        FillGrid(device, values);
                    }));
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() =>
                    {
                        MessageBox.Show(ex.Message);
                    }));
                }
            });
        }

        private void Btn_WriteDevice_Click(object sender, EventArgs e)
        {
        }

        // values 为 null 表示只铺点位不填值
        private void FillGrid(Device device, List<string>? values)
        {
            Dgv_DeviceData.Rows.Clear();

            for (int i = 0; i < device.Points.Count; i++)
            {
                DevicePoint point = device.Points[i];
                string value = values == null ? "" : values[i];
                string typeName = point.Type == PointType.Float ? "浮点" : "整数";

                Dgv_DeviceData.Rows.Add(point.Name, point.Address, typeName, value, "");
            }
        }
    }
}
