namespace MyModbusDemo
{
    partial class DeviceManagePage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Grp_Devices = new GroupBox();
            Dgv_Devices = new DataGridView();
            Col_DeviceName = new DataGridViewTextBoxColumn();
            Col_DeviceSlave = new DataGridViewTextBoxColumn();
            Col_DeviceState = new DataGridViewTextBoxColumn();
            Btn_ToggleDevice = new Button();
            Btn_EditDevice = new Button();
            Btn_DeleteDevice = new Button();
            Btn_AddDevice = new Button();
            Grp_Points = new GroupBox();
            Dgv_Points = new DataGridView();
            Col_PointName = new DataGridViewTextBoxColumn();
            Col_PointAddress = new DataGridViewTextBoxColumn();
            Col_PointUnit = new DataGridViewTextBoxColumn();
            Col_PointState = new DataGridViewTextBoxColumn();
            Btn_TogglePoint = new Button();
            Btn_EditPoint = new Button();
            Btn_DeletePoint = new Button();
            Btn_AddPoint = new Button();
            Grp_Devices.SuspendLayout();
            Grp_Points.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Devices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Points).BeginInit();
            SuspendLayout();
            // 
            // Grp_Devices
            // 
            Grp_Devices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Grp_Devices.BackColor = Color.White;
            Grp_Devices.Controls.Add(Dgv_Devices);
            Grp_Devices.Controls.Add(Btn_ToggleDevice);
            Grp_Devices.Controls.Add(Btn_EditDevice);
            Grp_Devices.Controls.Add(Btn_DeleteDevice);
            Grp_Devices.Controls.Add(Btn_AddDevice);
            Grp_Devices.Location = new Point(20, 20);
            Grp_Devices.Name = "Grp_Devices";
            Grp_Devices.Size = new Size(480, 664);
            Grp_Devices.TabIndex = 0;
            Grp_Devices.TabStop = false;
            Grp_Devices.Text = "设备";
            // 
            // Dgv_Devices
            // 
            Dgv_Devices.AllowUserToAddRows = false;
            Dgv_Devices.AllowUserToDeleteRows = false;
            Dgv_Devices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Devices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Devices.Columns.AddRange(new DataGridViewColumn[] { Col_DeviceName, Col_DeviceSlave, Col_DeviceState });
            Dgv_Devices.Location = new Point(12, 24);
            Dgv_Devices.MultiSelect = false;
            Dgv_Devices.Name = "Dgv_Devices";
            Dgv_Devices.ReadOnly = true;
            Dgv_Devices.RowHeadersVisible = false;
            Dgv_Devices.RowTemplate.Height = 26;
            Dgv_Devices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Devices.Size = new Size(456, 530);
            Dgv_Devices.TabIndex = 0;
            Dgv_Devices.SelectionChanged += Dgv_Devices_SelectionChanged;
            // 
            // Col_DeviceName
            // 
            Col_DeviceName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_DeviceName.HeaderText = "设备";
            Col_DeviceName.Name = "Col_DeviceName";
            Col_DeviceName.ReadOnly = true;
            // 
            // Col_DeviceSlave
            // 
            Col_DeviceSlave.HeaderText = "从站";
            Col_DeviceSlave.Name = "Col_DeviceSlave";
            Col_DeviceSlave.ReadOnly = true;
            Col_DeviceSlave.Width = 70;
            // 
            // Col_DeviceState
            // 
            Col_DeviceState.HeaderText = "状态";
            Col_DeviceState.Name = "Col_DeviceState";
            Col_DeviceState.ReadOnly = true;
            Col_DeviceState.Width = 100;
            // 
            // Btn_ToggleDevice
            // 
            Btn_ToggleDevice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_ToggleDevice.Location = new Point(12, 612);
            Btn_ToggleDevice.Name = "Btn_ToggleDevice";
            Btn_ToggleDevice.Size = new Size(150, 34);
            Btn_ToggleDevice.TabIndex = 1;
            Btn_ToggleDevice.Text = "停用 / 启用设备";
            Btn_ToggleDevice.UseVisualStyleBackColor = true;
            Btn_ToggleDevice.Click += Btn_ToggleDevice_Click;
            // 
            // Btn_EditDevice
            // 
            Btn_EditDevice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_EditDevice.Location = new Point(172, 612);
            Btn_EditDevice.Name = "Btn_EditDevice";
            Btn_EditDevice.Size = new Size(110, 34);
            Btn_EditDevice.TabIndex = 2;
            Btn_EditDevice.Text = "修改设备";
            Btn_EditDevice.UseVisualStyleBackColor = true;
            Btn_EditDevice.Click += Btn_EditDevice_Click;
            // 
            // Btn_DeleteDevice
            // 
            Btn_DeleteDevice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_DeleteDevice.Location = new Point(12, 568);
            Btn_DeleteDevice.Name = "Btn_DeleteDevice";
            Btn_DeleteDevice.Size = new Size(110, 34);
            Btn_DeleteDevice.TabIndex = 3;
            Btn_DeleteDevice.Text = "删除设备";
            Btn_DeleteDevice.UseVisualStyleBackColor = true;
            Btn_DeleteDevice.Click += Btn_DeleteDevice_Click;
            // 
            // Btn_AddDevice
            // 
            Btn_AddDevice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_AddDevice.Location = new Point(172, 568);
            Btn_AddDevice.Name = "Btn_AddDevice";
            Btn_AddDevice.Size = new Size(110, 34);
            Btn_AddDevice.TabIndex = 4;
            Btn_AddDevice.Text = "添加设备";
            Btn_AddDevice.UseVisualStyleBackColor = true;
            Btn_AddDevice.Click += Btn_AddDevice_Click;
            // 
            // Grp_Points
            // 
            Grp_Points.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Grp_Points.BackColor = Color.White;
            Grp_Points.Controls.Add(Dgv_Points);
            Grp_Points.Controls.Add(Btn_TogglePoint);
            Grp_Points.Controls.Add(Btn_EditPoint);
            Grp_Points.Controls.Add(Btn_DeletePoint);
            Grp_Points.Controls.Add(Btn_AddPoint);
            Grp_Points.Location = new Point(520, 20);
            Grp_Points.Name = "Grp_Points";
            Grp_Points.Size = new Size(480, 664);
            Grp_Points.TabIndex = 1;
            Grp_Points.TabStop = false;
            Grp_Points.Text = "点位";
            // 
            // Dgv_Points
            // 
            Dgv_Points.AllowUserToAddRows = false;
            Dgv_Points.AllowUserToDeleteRows = false;
            Dgv_Points.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Points.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Points.Columns.AddRange(new DataGridViewColumn[] { Col_PointName, Col_PointAddress, Col_PointUnit, Col_PointState });
            Dgv_Points.Location = new Point(12, 24);
            Dgv_Points.MultiSelect = false;
            Dgv_Points.Name = "Dgv_Points";
            Dgv_Points.ReadOnly = true;
            Dgv_Points.RowHeadersVisible = false;
            Dgv_Points.RowTemplate.Height = 26;
            Dgv_Points.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Points.Size = new Size(456, 530);
            Dgv_Points.TabIndex = 0;
            // 
            // Col_PointName
            // 
            Col_PointName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_PointName.HeaderText = "点位";
            Col_PointName.Name = "Col_PointName";
            Col_PointName.ReadOnly = true;
            // 
            // Col_PointAddress
            // 
            Col_PointAddress.HeaderText = "地址";
            Col_PointAddress.Name = "Col_PointAddress";
            Col_PointAddress.ReadOnly = true;
            Col_PointAddress.Width = 70;
            // 
            // Col_PointUnit
            // 
            Col_PointUnit.HeaderText = "单位";
            Col_PointUnit.Name = "Col_PointUnit";
            Col_PointUnit.ReadOnly = true;
            Col_PointUnit.Width = 80;
            // 
            // Col_PointState
            // 
            Col_PointState.HeaderText = "状态";
            Col_PointState.Name = "Col_PointState";
            Col_PointState.ReadOnly = true;
            Col_PointState.Width = 100;
            // 
            // Btn_TogglePoint
            // 
            Btn_TogglePoint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_TogglePoint.Location = new Point(12, 612);
            Btn_TogglePoint.Name = "Btn_TogglePoint";
            Btn_TogglePoint.Size = new Size(150, 34);
            Btn_TogglePoint.TabIndex = 1;
            Btn_TogglePoint.Text = "停用 / 启用点位";
            Btn_TogglePoint.UseVisualStyleBackColor = true;
            Btn_TogglePoint.Click += Btn_TogglePoint_Click;
            // 
            // Btn_EditPoint
            // 
            Btn_EditPoint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_EditPoint.Location = new Point(172, 612);
            Btn_EditPoint.Name = "Btn_EditPoint";
            Btn_EditPoint.Size = new Size(110, 34);
            Btn_EditPoint.TabIndex = 2;
            Btn_EditPoint.Text = "修改点位";
            Btn_EditPoint.UseVisualStyleBackColor = true;
            Btn_EditPoint.Click += Btn_EditPoint_Click;
            // 
            // Btn_DeletePoint
            // 
            Btn_DeletePoint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_DeletePoint.Location = new Point(12, 568);
            Btn_DeletePoint.Name = "Btn_DeletePoint";
            Btn_DeletePoint.Size = new Size(110, 34);
            Btn_DeletePoint.TabIndex = 3;
            Btn_DeletePoint.Text = "删除点位";
            Btn_DeletePoint.UseVisualStyleBackColor = true;
            Btn_DeletePoint.Click += Btn_DeletePoint_Click;
            // 
            // Btn_AddPoint
            // 
            Btn_AddPoint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Btn_AddPoint.Location = new Point(172, 568);
            Btn_AddPoint.Name = "Btn_AddPoint";
            Btn_AddPoint.Size = new Size(110, 34);
            Btn_AddPoint.TabIndex = 4;
            Btn_AddPoint.Text = "添加点位";
            Btn_AddPoint.UseVisualStyleBackColor = true;
            Btn_AddPoint.Click += Btn_AddPoint_Click;
            // 
            // DeviceManagePage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Grp_Points);
            Controls.Add(Grp_Devices);
            Name = "DeviceManagePage";
            Size = new Size(1020, 704);
            Grp_Devices.ResumeLayout(false);
            Grp_Points.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_Devices).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dgv_Points).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Grp_Devices;
        private DataGridView Dgv_Devices;
        private DataGridViewTextBoxColumn Col_DeviceName;
        private DataGridViewTextBoxColumn Col_DeviceSlave;
        private DataGridViewTextBoxColumn Col_DeviceState;
        private Button Btn_ToggleDevice;
        private Button Btn_EditDevice;
        private Button Btn_DeleteDevice;
        private Button Btn_AddDevice;
        private GroupBox Grp_Points;
        private DataGridView Dgv_Points;
        private DataGridViewTextBoxColumn Col_PointName;
        private DataGridViewTextBoxColumn Col_PointAddress;
        private DataGridViewTextBoxColumn Col_PointUnit;
        private DataGridViewTextBoxColumn Col_PointState;
        private Button Btn_TogglePoint;
        private Button Btn_EditPoint;
        private Button Btn_DeletePoint;
        private Button Btn_AddPoint;
    }
}
