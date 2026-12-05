namespace MyModbusDemo
{
    partial class LogPage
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
            Dgv_Log = new DataGridView();
            Col_LogTime = new DataGridViewTextBoxColumn();
            Col_LogType = new DataGridViewTextBoxColumn();
            Col_LogDevice = new DataGridViewTextBoxColumn();
            Col_LogContent = new DataGridViewTextBoxColumn();
            Btn_ExportLog = new Button();
            Btn_SearchLog = new Button();
            Cmb_Device = new ComboBox();
            Lable_Device = new Label();
            Cmb_LogType = new ComboBox();
            Lable_LogType = new Label();
            Dtp_End = new DateTimePicker();
            Lable_TimeTo = new Label();
            Dtp_Start = new DateTimePicker();
            Lable_TimeRange = new Label();
            ((System.ComponentModel.ISupportInitialize)Dgv_Log).BeginInit();
            SuspendLayout();
            // 
            // Dgv_Log
            // 
            Dgv_Log.AllowUserToAddRows = false;
            Dgv_Log.AllowUserToDeleteRows = false;
            Dgv_Log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Log.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Log.Columns.AddRange(new DataGridViewColumn[] { Col_LogTime, Col_LogType, Col_LogDevice, Col_LogContent });
            Dgv_Log.Location = new Point(20, 66);
            Dgv_Log.MultiSelect = false;
            Dgv_Log.Name = "Dgv_Log";
            Dgv_Log.ReadOnly = true;
            Dgv_Log.RowHeadersVisible = false;
            Dgv_Log.RowTemplate.Height = 26;
            Dgv_Log.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Log.Size = new Size(980, 618);
            Dgv_Log.TabIndex = 8;
            // 
            // Col_LogTime
            // 
            Col_LogTime.HeaderText = "时间";
            Col_LogTime.Name = "Col_LogTime";
            Col_LogTime.ReadOnly = true;
            Col_LogTime.Width = 160;
            // 
            // Col_LogType
            // 
            Col_LogType.HeaderText = "类型";
            Col_LogType.Name = "Col_LogType";
            Col_LogType.ReadOnly = true;
            Col_LogType.Width = 90;
            // 
            // Col_LogDevice
            // 
            Col_LogDevice.HeaderText = "设备";
            Col_LogDevice.Name = "Col_LogDevice";
            Col_LogDevice.ReadOnly = true;
            Col_LogDevice.Width = 160;
            // 
            // Col_LogContent
            // 
            Col_LogContent.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_LogContent.HeaderText = "日志内容";
            Col_LogContent.Name = "Col_LogContent";
            Col_LogContent.ReadOnly = true;
            // 
            // Btn_ExportLog
            // 
            Btn_ExportLog.Location = new Point(910, 18);
            Btn_ExportLog.Name = "Btn_ExportLog";
            Btn_ExportLog.Size = new Size(90, 32);
            Btn_ExportLog.TabIndex = 9;
            Btn_ExportLog.Text = "导出";
            Btn_ExportLog.UseVisualStyleBackColor = true;
            // 
            // Btn_SearchLog
            // 
            Btn_SearchLog.Location = new Point(812, 18);
            Btn_SearchLog.Name = "Btn_SearchLog";
            Btn_SearchLog.Size = new Size(90, 32);
            Btn_SearchLog.TabIndex = 8;
            Btn_SearchLog.Text = "查询";
            Btn_SearchLog.UseVisualStyleBackColor = true;
            // 
            // Cmb_Device
            // 
            Cmb_Device.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Device.FormattingEnabled = true;
            Cmb_Device.Location = new Point(708, 20);
            Cmb_Device.Name = "Cmb_Device";
            Cmb_Device.Size = new Size(98, 28);
            Cmb_Device.TabIndex = 7;
            // 
            // Lable_Device
            // 
            Lable_Device.AutoSize = true;
            Lable_Device.Location = new Point(664, 24);
            Lable_Device.Name = "Lable_Device";
            Lable_Device.Size = new Size(40, 20);
            Lable_Device.TabIndex = 6;
            Lable_Device.Text = "设备:";
            // 
            // Cmb_LogType
            // 
            Cmb_LogType.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_LogType.FormattingEnabled = true;
            Cmb_LogType.Items.AddRange(new object[] { "全部", "报警", "通讯", "操作" });
            Cmb_LogType.Location = new Point(532, 20);
            Cmb_LogType.Name = "Cmb_LogType";
            Cmb_LogType.Size = new Size(120, 28);
            Cmb_LogType.TabIndex = 5;
            Cmb_LogType.SelectedIndex = 0;
            // 
            // Lable_LogType
            // 
            Lable_LogType.AutoSize = true;
            Lable_LogType.Location = new Point(486, 24);
            Lable_LogType.Name = "Lable_LogType";
            Lable_LogType.Size = new Size(40, 20);
            Lable_LogType.TabIndex = 4;
            Lable_LogType.Text = "类型:";
            // 
            // Dtp_End
            // 
            Dtp_End.CustomFormat = "yyyy-MM-dd HH:mm";
            Dtp_End.Format = DateTimePickerFormat.Custom;
            Dtp_End.Location = new Point(300, 20);
            Dtp_End.Name = "Dtp_End";
            Dtp_End.Size = new Size(160, 27);
            Dtp_End.TabIndex = 3;
            // 
            // Lable_TimeTo
            // 
            Lable_TimeTo.AutoSize = true;
            Lable_TimeTo.Location = new Point(266, 24);
            Lable_TimeTo.Name = "Lable_TimeTo";
            Lable_TimeTo.Size = new Size(20, 20);
            Lable_TimeTo.TabIndex = 2;
            Lable_TimeTo.Text = "至";
            // 
            // Dtp_Start
            // 
            Dtp_Start.CustomFormat = "yyyy-MM-dd HH:mm";
            Dtp_Start.Format = DateTimePickerFormat.Custom;
            Dtp_Start.Location = new Point(96, 20);
            Dtp_Start.Name = "Dtp_Start";
            Dtp_Start.Size = new Size(160, 27);
            Dtp_Start.TabIndex = 1;
            // 
            // Lable_TimeRange
            // 
            Lable_TimeRange.AutoSize = true;
            Lable_TimeRange.Location = new Point(20, 24);
            Lable_TimeRange.Name = "Lable_TimeRange";
            Lable_TimeRange.Size = new Size(61, 20);
            Lable_TimeRange.TabIndex = 0;
            Lable_TimeRange.Text = "时间范围:";
            // 
            // LogPage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Dgv_Log);
            Controls.Add(Btn_ExportLog);
            Controls.Add(Btn_SearchLog);
            Controls.Add(Cmb_Device);
            Controls.Add(Lable_Device);
            Controls.Add(Cmb_LogType);
            Controls.Add(Lable_LogType);
            Controls.Add(Dtp_End);
            Controls.Add(Lable_TimeTo);
            Controls.Add(Dtp_Start);
            Controls.Add(Lable_TimeRange);
            Name = "LogPage";
            Size = new Size(1020, 704);
            ((System.ComponentModel.ISupportInitialize)Dgv_Log).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Dgv_Log;
        private DataGridViewTextBoxColumn Col_LogTime;
        private DataGridViewTextBoxColumn Col_LogType;
        private DataGridViewTextBoxColumn Col_LogDevice;
        private DataGridViewTextBoxColumn Col_LogContent;
        private Button Btn_ExportLog;
        private Button Btn_SearchLog;
        private ComboBox Cmb_Device;
        private Label Lable_Device;
        private ComboBox Cmb_LogType;
        private Label Lable_LogType;
        private DateTimePicker Dtp_End;
        private Label Lable_TimeTo;
        private DateTimePicker Dtp_Start;
        private Label Lable_TimeRange;
    }
}
