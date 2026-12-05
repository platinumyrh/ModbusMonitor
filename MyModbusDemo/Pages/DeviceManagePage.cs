using MyModbusDemo.Models;

namespace MyModbusDemo
{
    public partial class DeviceManagePage : UserControl
    {
        public DeviceManagePage()
        {
            InitializeComponent();

            FillDevices();
            FillPoints(false);
        }

        // 表格行和按 Id 排序后的设备快照一一对应，所以选中行号就是设备下标
        private void FillDevices()
        {
            int current = Dgv_Devices.CurrentRow?.Index ?? 0;

            Dgv_Devices.Rows.Clear();

            foreach (Device device in DeviceStore.Snapshot())
            {
                Dgv_Devices.Rows.Add(device.Name, device.SlaveId, device.Enabled ? "启用" : "已停用");
            }

            SelectRow(Dgv_Devices, current);
        }

        // 选中哪台设备，右边就列它的点位
        private void Dgv_Devices_SelectionChanged(object? sender, EventArgs e)
        {
            FillPoints(false);
        }

        // 换设备时点位从第一行开始选；停用按钮重画表格时要把选中行留在原位
        private void FillPoints(bool keepSelection)
        {
            int current = keepSelection ? Dgv_Points.CurrentRow?.Index ?? 0 : 0;

            Dgv_Points.Rows.Clear();

            Device? device = CurrentDevice();
            if (device == null) return;

            foreach (DevicePoint point in device.PointSnapshot())
            {
                Dgv_Points.Rows.Add(point.Name, point.Address, point.Unit, point.Enabled ? "启用" : "已停用");
            }

            SelectRow(Dgv_Points, current);
        }

        // 重画表格后把选中行放回原位：只设 Selected 不改当前单元格，按钮再点一次就作用到别的行上了
        private static void SelectRow(DataGridView grid, int index)
        {
            if (grid.Rows.Count == 0) return;

            grid.CurrentCell = grid.Rows[Math.Min(index, grid.Rows.Count - 1)].Cells[0];
        }

        private Device? CurrentDevice()
        {
            int index = Dgv_Devices.CurrentRow?.Index ?? -1;
            Device[] devices = DeviceStore.Snapshot();

            return index >= 0 && index < devices.Length ? devices[index] : null;
        }

        private DevicePoint? CurrentPoint()
        {
            Device? device = CurrentDevice();
            int index = Dgv_Points.CurrentRow?.Index ?? -1;

            if (device == null || index < 0) return null;

            DevicePoint[] points = device.PointSnapshot();

            return index < points.Length ? points[index] : null;
        }

        private void Btn_ToggleDevice_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            if (device == null) return;

            DeviceStore.SetEnabled(device, !device.Enabled);

            FillDevices();
        }

        private void Btn_TogglePoint_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            DevicePoint? point = CurrentPoint();
            if (device == null || point == null) return;

            DeviceStore.SetPointEnabled(device, point, !point.Enabled);

            FillPoints(true);
        }

        private void Btn_DeleteDevice_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            if (device == null) return;

            DialogResult result = MessageBox.Show(
                "删除设备“" + device.Name + "”和它名下的 " + device.PointSnapshot().Length + " 个点位？\n历史采样和报警记录会保留。",
                "删除设备", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (result != DialogResult.OK) return;

            DeviceStore.Remove(device);

            FillDevices();
            FillPoints(false);
        }

        private void Btn_DeletePoint_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            DevicePoint? point = CurrentPoint();
            if (device == null || point == null) return;

            DialogResult result = MessageBox.Show(
                "删除点位“" + point.Name + "”？\n历史采样和报警记录会保留。",
                "删除点位", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (result != DialogResult.OK) return;

            DeviceStore.RemovePoint(device, point);

            FillPoints(true);
        }

        private void Btn_EditDevice_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            if (device == null) return;

            Form_EditDevice form = new Form_EditDevice(device);
            form.ShowDialog();

            // 名称和从站号可能变了，两张表都重画一遍
            FillDevices();
            FillPoints(false);
        }

        private void Btn_EditPoint_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            DevicePoint? point = CurrentPoint();
            if (device == null || point == null) return;

            Form_EditPoint form = new Form_EditPoint(device, point);
            form.ShowDialog();

            FillPoints(true);
        }

        private void Btn_AddPoint_Click(object? sender, EventArgs e)
        {
            Device? device = CurrentDevice();
            if (device == null) return;

            Form_AddPoint form = new Form_AddPoint(device);
            form.ShowDialog();

            // 新点位已经进内存了，把点位表重画一遍
            FillPoints(true);
        }

        private void Btn_AddDevice_Click(object? sender, EventArgs e)
        {
            Form_AddDevice form = new Form_AddDevice();
            form.ShowDialog();

            // 新增的设备已经进内存了，这里把两张表重画一遍
            FillDevices();
            FillPoints(false);
        }
    }
}
