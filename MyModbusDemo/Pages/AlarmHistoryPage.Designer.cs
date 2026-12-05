namespace MyModbusDemo
{
    partial class AlarmHistoryPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise false.</param>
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
            Dgv_Alarm = new DataGridView();
            Col_StartTime = new DataGridViewTextBoxColumn();
            Col_EndTime = new DataGridViewTextBoxColumn();
            Col_Device = new DataGridViewTextBoxColumn();
            Col_Point = new DataGridViewTextBoxColumn();
            Col_Content = new DataGridViewTextBoxColumn();
            Col_State = new DataGridViewTextBoxColumn();
            Btn_ExportAlarm = new Button();
            Btn_SearchAlarm = new Button();
            Cmb_Device = new ComboBox();
            Lable_Device = new Label();
            Cmb_AlarmType = new ComboBox();
            Lable_AlarmType = new Label();
            Dtp_End = new DateTimePicker();
            Lable_TimeTo = new Label();
            Dtp_Start = new DateTimePicker();
            Lable_TimeRange = new Label();
            ((System.ComponentModel.ISupportInitialize)Dgv_Alarm).BeginInit();
            SuspendLayout();
            //
            // Dgv_Alarm
            //
            Dgv_Alarm.AllowUserToAddRows = false;
            Dgv_Alarm.AllowUserToDeleteRows = false;
            Dgv_Alarm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Alarm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Alarm.Columns.AddRange(new DataGridViewColumn[] { Col_StartTime, Col_EndTime, Col_Device, Col_Point, Col_Content, Col_State });
            Dgv_Alarm.Location = new Point(20, 66);
            Dgv_Alarm.MultiSelect = false;
            Dgv_Alarm.Name = "Dgv_Alarm";
            Dgv_Alarm.ReadOnly = true;
            Dgv_Alarm.RowHeadersVisible = false;
            Dgv_Alarm.RowTemplate.Height = 26;
            Dgv_Alarm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Alarm.Size = new Size(980, 618);
            Dgv_Alarm.TabIndex = 8;
            //
            // Col_StartTime
            //
            Col_StartTime.HeaderText = "开始时间";
            Col_StartTime.Name = "Col_StartTime";
            Col_StartTime.ReadOnly = true;
            Col_StartTime.Width = 160;
            //
            // Col_EndTime
            //
            Col_EndTime.HeaderText = "结束时间";
            Col_EndTime.Name = "Col_EndTime";
            Col_EndTime.ReadOnly = true;
            Col_EndTime.Width = 160;
            //
            // Col_Device
            //
            Col_Device.HeaderText = "设备";
            Col_Device.Name = "Col_Device";
            Col_Device.ReadOnly = true;
            Col_Device.Width = 150;
            //
            // Col_Point
            //
            Col_Point.HeaderText = "点位";
            Col_Point.Name = "Col_Point";
            Col_Point.ReadOnly = true;
            Col_Point.Width = 130;
            //
            // Col_Content
            //
            Col_Content.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_Content.HeaderText = "报警内容";
            Col_Content.Name = "Col_Content";
            Col_Content.ReadOnly = true;
            //
            // Col_State
            //
            Col_State.HeaderText = "状态";
            Col_State.Name = "Col_State";
            Col_State.ReadOnly = true;
            Col_State.Width = 80;
            //
            // Btn_ExportAlarm
            //
            Btn_ExportAlarm.Location = new Point(910, 18);
            Btn_ExportAlarm.Name = "Btn_ExportAlarm";
            Btn_ExportAlarm.Size = new Size(90, 32);
            Btn_ExportAlarm.TabIndex = 9;
            Btn_ExportAlarm.Text = "导出";
            Btn_ExportAlarm.UseVisualStyleBackColor = true;
            //
            // Btn_SearchAlarm
            //
            Btn_SearchAlarm.Location = new Point(812, 18);
            Btn_SearchAlarm.Name = "Btn_SearchAlarm";
            Btn_SearchAlarm.Size = new Size(90, 32);
            Btn_SearchAlarm.TabIndex = 8;
            Btn_SearchAlarm.Text = "查询";
            Btn_SearchAlarm.UseVisualStyleBackColor = true;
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
            // Cmb_AlarmType
            //
            Cmb_AlarmType.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_AlarmType.FormattingEnabled = true;
            Cmb_AlarmType.Items.AddRange(new object[] { "全部", "超上限", "低于下限" });
            Cmb_AlarmType.Location = new Point(532, 20);
            Cmb_AlarmType.Name = "Cmb_AlarmType";
            Cmb_AlarmType.Size = new Size(120, 28);
            Cmb_AlarmType.TabIndex = 5;
            Cmb_AlarmType.SelectedIndex = 0;
            //
            // Lable_AlarmType
            //
            Lable_AlarmType.AutoSize = true;
            Lable_AlarmType.Location = new Point(486, 24);
            Lable_AlarmType.Name = "Lable_AlarmType";
            Lable_AlarmType.Size = new Size(40, 20);
            Lable_AlarmType.TabIndex = 4;
            Lable_AlarmType.Text = "类型:";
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
            // AlarmHistoryPage
            //
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Dgv_Alarm);
            Controls.Add(Btn_ExportAlarm);
            Controls.Add(Btn_SearchAlarm);
            Controls.Add(Cmb_Device);
            Controls.Add(Lable_Device);
            Controls.Add(Cmb_AlarmType);
            Controls.Add(Lable_AlarmType);
            Controls.Add(Dtp_End);
            Controls.Add(Lable_TimeTo);
            Controls.Add(Dtp_Start);
            Controls.Add(Lable_TimeRange);
            Name = "AlarmHistoryPage";
            Size = new Size(1020, 704);
            ((System.ComponentModel.ISupportInitialize)Dgv_Alarm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Dgv_Alarm;
        private DataGridViewTextBoxColumn Col_StartTime;
        private DataGridViewTextBoxColumn Col_EndTime;
        private DataGridViewTextBoxColumn Col_Device;
        private DataGridViewTextBoxColumn Col_Point;
        private DataGridViewTextBoxColumn Col_Content;
        private DataGridViewTextBoxColumn Col_State;
        private Button Btn_ExportAlarm;
        private Button Btn_SearchAlarm;
        private ComboBox Cmb_Device;
        private Label Lable_Device;
        private ComboBox Cmb_AlarmType;
        private Label Lable_AlarmType;
        private DateTimePicker Dtp_End;
        private Label Lable_TimeTo;
        private DateTimePicker Dtp_Start;
        private Label Lable_TimeRange;
    }
}
