namespace MyModbusDemo
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Grp_Connection = new GroupBox();
            label2 = new Label();
            Cmb_ChooseMethod = new ComboBox();
            Btn_CreateMaster = new Button();
            Lable_ConnStatus = new Label();
            label1 = new Label();
            Cmb_ChooseDevice = new ComboBox();
            Btn_ReadDevice = new Button();
            Btn_WriteDevice = new Button();
            Grp_Data = new GroupBox();
            Dgv_DeviceData = new DataGridView();
            Col_PointName = new DataGridViewTextBoxColumn();
            Col_Address = new DataGridViewTextBoxColumn();
            Col_Type = new DataGridViewTextBoxColumn();
            Col_ReadValue = new DataGridViewTextBoxColumn();
            Col_WriteValue = new DataGridViewTextBoxColumn();
            Grp_Connection.SuspendLayout();
            Grp_Data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_DeviceData).BeginInit();
            SuspendLayout();
            // 
            // Grp_Connection
            // 
            Grp_Connection.Controls.Add(label2);
            Grp_Connection.Controls.Add(Cmb_ChooseMethod);
            Grp_Connection.Controls.Add(Btn_CreateMaster);
            Grp_Connection.Controls.Add(Lable_ConnStatus);
            Grp_Connection.Controls.Add(label1);
            Grp_Connection.Controls.Add(Cmb_ChooseDevice);
            Grp_Connection.Controls.Add(Btn_ReadDevice);
            Grp_Connection.Controls.Add(Btn_WriteDevice);
            Grp_Connection.Location = new Point(14, 14);
            Grp_Connection.Name = "Grp_Connection";
            Grp_Connection.Size = new Size(356, 220);
            Grp_Connection.TabIndex = 0;
            Grp_Connection.TabStop = false;
            Grp_Connection.Text = "连接与设备";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 40);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 0;
            label2.Text = "通信方式:";
            // 
            // Cmb_ChooseMethod
            // 
            Cmb_ChooseMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_ChooseMethod.FormattingEnabled = true;
            Cmb_ChooseMethod.Items.AddRange(new object[] { "网口通信", "串口通信" });
            Cmb_ChooseMethod.Location = new Point(100, 36);
            Cmb_ChooseMethod.Name = "Cmb_ChooseMethod";
            Cmb_ChooseMethod.Size = new Size(150, 28);
            Cmb_ChooseMethod.TabIndex = 1;
            Cmb_ChooseMethod.SelectedIndex = 0;
            Cmb_ChooseMethod.SelectedIndexChanged += Cmb_ChooseMethod_SelectedIndexChanged;
            // 
            // Btn_CreateMaster
            // 
            Btn_CreateMaster.Location = new Point(14, 80);
            Btn_CreateMaster.Name = "Btn_CreateMaster";
            Btn_CreateMaster.Size = new Size(100, 30);
            Btn_CreateMaster.TabIndex = 2;
            Btn_CreateMaster.Text = "创建主站";
            Btn_CreateMaster.UseVisualStyleBackColor = true;
            Btn_CreateMaster.Click += Btn_CreateMaster_Click;
            // 
            // Lable_ConnStatus
            // 
            Lable_ConnStatus.AutoSize = true;
            Lable_ConnStatus.Location = new Point(128, 85);
            Lable_ConnStatus.Name = "Lable_ConnStatus";
            Lable_ConnStatus.Size = new Size(53, 20);
            Lable_ConnStatus.TabIndex = 3;
            Lable_ConnStatus.Text = "未连接";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 132);
            label1.Name = "label1";
            label1.Size = new Size(164, 20);
            label1.TabIndex = 4;
            label1.Text = "请选择要操作的设备:";
            // 
            // Cmb_ChooseDevice
            // 
            Cmb_ChooseDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_ChooseDevice.FormattingEnabled = true;
            Cmb_ChooseDevice.Location = new Point(184, 129);
            Cmb_ChooseDevice.Name = "Cmb_ChooseDevice";
            Cmb_ChooseDevice.Size = new Size(150, 28);
            Cmb_ChooseDevice.TabIndex = 5;
            Cmb_ChooseDevice.SelectedIndexChanged += Cmb_ChooseDevice_SelectedIndexChanged;
            // 
            // Btn_ReadDevice
            // 
            Btn_ReadDevice.Location = new Point(14, 172);
            Btn_ReadDevice.Name = "Btn_ReadDevice";
            Btn_ReadDevice.Size = new Size(130, 30);
            Btn_ReadDevice.TabIndex = 6;
            Btn_ReadDevice.Text = "读取设备数据";
            Btn_ReadDevice.UseVisualStyleBackColor = true;
            Btn_ReadDevice.Click += Btn_ReadDevice_Click;
            // 
            // Btn_WriteDevice
            // 
            Btn_WriteDevice.Location = new Point(160, 172);
            Btn_WriteDevice.Name = "Btn_WriteDevice";
            Btn_WriteDevice.Size = new Size(110, 30);
            Btn_WriteDevice.TabIndex = 7;
            Btn_WriteDevice.Text = "写入数据";
            Btn_WriteDevice.UseVisualStyleBackColor = true;
            Btn_WriteDevice.Click += Btn_WriteDevice_Click;
            // 
            // Grp_Data
            // 
            Grp_Data.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Grp_Data.Controls.Add(Dgv_DeviceData);
            Grp_Data.Location = new Point(382, 14);
            Grp_Data.Name = "Grp_Data";
            Grp_Data.Size = new Size(592, 540);
            Grp_Data.TabIndex = 1;
            Grp_Data.TabStop = false;
            Grp_Data.Text = "设备数据";
            // 
            // Dgv_DeviceData
            // 
            Dgv_DeviceData.AllowUserToAddRows = false;
            Dgv_DeviceData.AllowUserToDeleteRows = false;
            Dgv_DeviceData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_DeviceData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_DeviceData.Columns.AddRange(new DataGridViewColumn[] { Col_PointName, Col_Address, Col_Type, Col_ReadValue, Col_WriteValue });
            Dgv_DeviceData.Location = new Point(12, 28);
            Dgv_DeviceData.MultiSelect = false;
            Dgv_DeviceData.Name = "Dgv_DeviceData";
            Dgv_DeviceData.RowHeadersVisible = false;
            Dgv_DeviceData.RowTemplate.Height = 28;
            Dgv_DeviceData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_DeviceData.Size = new Size(568, 500);
            Dgv_DeviceData.TabIndex = 0;
            // 
            // Col_PointName
            // 
            Col_PointName.HeaderText = "点位名称";
            Col_PointName.Name = "Col_PointName";
            Col_PointName.ReadOnly = true;
            Col_PointName.Width = 160;
            // 
            // Col_Address
            // 
            Col_Address.HeaderText = "地址";
            Col_Address.Name = "Col_Address";
            Col_Address.ReadOnly = true;
            Col_Address.Width = 70;
            // 
            // Col_Type
            // 
            Col_Type.HeaderText = "类型";
            Col_Type.Name = "Col_Type";
            Col_Type.ReadOnly = true;
            Col_Type.Width = 70;
            // 
            // Col_ReadValue
            // 
            Col_ReadValue.HeaderText = "读取值";
            Col_ReadValue.Name = "Col_ReadValue";
            Col_ReadValue.ReadOnly = true;
            Col_ReadValue.Width = 130;
            // 
            // Col_WriteValue
            // 
            Col_WriteValue.HeaderText = "写入值";
            Col_WriteValue.Name = "Col_WriteValue";
            Col_WriteValue.Width = 130;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(988, 566);
            Controls.Add(Grp_Data);
            Controls.Add(Grp_Connection);
            Margin = new Padding(2);
            MinimumSize = new Size(900, 400);
            Name = "Form1";
            Text = "Modbus 设备采集";
            Grp_Connection.ResumeLayout(false);
            Grp_Connection.PerformLayout();
            Grp_Data.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_DeviceData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Grp_Connection;
        private Label label2;
        private ComboBox Cmb_ChooseMethod;
        private Button Btn_CreateMaster;
        private Label Lable_ConnStatus;
        private Label label1;
        private ComboBox Cmb_ChooseDevice;
        private Button Btn_ReadDevice;
        private Button Btn_WriteDevice;
        private GroupBox Grp_Data;
        private DataGridView Dgv_DeviceData;
        private DataGridViewTextBoxColumn Col_PointName;
        private DataGridViewTextBoxColumn Col_Address;
        private DataGridViewTextBoxColumn Col_Type;
        private DataGridViewTextBoxColumn Col_ReadValue;
        private DataGridViewTextBoxColumn Col_WriteValue;
    }
}
