namespace MyModbusDemo
{
    partial class MonitorPage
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
            components = new System.ComponentModel.Container();
            Lable_AlarmCount = new Label();
            Panel_Devices = new FlowLayoutPanel();
            Grp_Alarm = new GroupBox();
            Dgv_Alarm = new DataGridView();
            Col_AlarmTime = new DataGridViewTextBoxColumn();
            Col_AlarmDevice = new DataGridViewTextBoxColumn();
            Col_AlarmPoint = new DataGridViewTextBoxColumn();
            Col_AlarmText = new DataGridViewTextBoxColumn();
            Col_AlarmState = new DataGridViewTextBoxColumn();
            Timer_Refresh = new System.Windows.Forms.Timer(components);
            Grp_Curve = new GroupBox();
            Cmb_Point = new ComboBox();
            Btn_ResetView = new Button();
            Plot_Realtime = new ScottPlot.WinForms.FormsPlot();
            Grp_Alarm.SuspendLayout();
            Grp_Curve.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Dgv_Alarm).BeginInit();
            SuspendLayout();
            // 
            // Lable_AlarmCount
            // 
            Lable_AlarmCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Lable_AlarmCount.AutoSize = true;
            Lable_AlarmCount.ForeColor = Color.FromArgb(190, 40, 40);
            Lable_AlarmCount.Location = new Point(840, 10);
            Lable_AlarmCount.Name = "Lable_AlarmCount";
            Lable_AlarmCount.Size = new Size(90, 20);
            Lable_AlarmCount.TabIndex = 0;
            Lable_AlarmCount.Text = "活动报警：0";
            // 
            // Panel_Devices
            // 
            Panel_Devices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Panel_Devices.AutoScroll = true;
            Panel_Devices.Location = new Point(20, 42);
            Panel_Devices.Name = "Panel_Devices";
            Panel_Devices.Size = new Size(980, 250);
            Panel_Devices.TabIndex = 1;
            Panel_Devices.WrapContents = true;
            // 
            // Grp_Alarm
            // 
            Grp_Alarm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Grp_Alarm.BackColor = Color.White;
            Grp_Alarm.Controls.Add(Dgv_Alarm);
            Grp_Alarm.Location = new Point(20, 302);
            Grp_Alarm.Name = "Grp_Alarm";
            Grp_Alarm.Size = new Size(980, 180);
            Grp_Alarm.TabIndex = 4;
            Grp_Alarm.TabStop = false;
            Grp_Alarm.Text = "当前报警";
            // 
            // Dgv_Alarm
            // 
            Dgv_Alarm.AllowUserToAddRows = false;
            Dgv_Alarm.AllowUserToDeleteRows = false;
            Dgv_Alarm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_Alarm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_Alarm.Columns.AddRange(new DataGridViewColumn[] { Col_AlarmTime, Col_AlarmDevice, Col_AlarmPoint, Col_AlarmText, Col_AlarmState });
            Dgv_Alarm.Location = new Point(12, 24);
            Dgv_Alarm.MultiSelect = false;
            Dgv_Alarm.Name = "Dgv_Alarm";
            Dgv_Alarm.ReadOnly = true;
            Dgv_Alarm.RowHeadersVisible = false;
            Dgv_Alarm.RowTemplate.Height = 26;
            Dgv_Alarm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Dgv_Alarm.Size = new Size(956, 144);
            Dgv_Alarm.TabIndex = 0;
            // 
            // Col_AlarmTime
            // 
            Col_AlarmTime.HeaderText = "时间";
            Col_AlarmTime.Name = "Col_AlarmTime";
            Col_AlarmTime.ReadOnly = true;
            Col_AlarmTime.Width = 150;
            // 
            // Col_AlarmDevice
            // 
            Col_AlarmDevice.HeaderText = "设备";
            Col_AlarmDevice.Name = "Col_AlarmDevice";
            Col_AlarmDevice.ReadOnly = true;
            Col_AlarmDevice.Width = 140;
            // 
            // Col_AlarmPoint
            // 
            Col_AlarmPoint.HeaderText = "点位";
            Col_AlarmPoint.Name = "Col_AlarmPoint";
            Col_AlarmPoint.ReadOnly = true;
            Col_AlarmPoint.Width = 140;
            // 
            // Col_AlarmText
            // 
            Col_AlarmText.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Col_AlarmText.HeaderText = "报警内容";
            Col_AlarmText.Name = "Col_AlarmText";
            Col_AlarmText.ReadOnly = true;
            // 
            // Col_AlarmState
            // 
            Col_AlarmState.HeaderText = "状态";
            Col_AlarmState.Name = "Col_AlarmState";
            Col_AlarmState.ReadOnly = true;
            Col_AlarmState.Width = 90;
            // 
            // Timer_Refresh
            // 
            Timer_Refresh.Interval = 500;
            Timer_Refresh.Tick += Timer_Refresh_Tick;
            // 
            // Grp_Curve
            // 
            Grp_Curve.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Grp_Curve.BackColor = Color.White;
            Grp_Curve.Controls.Add(Plot_Realtime);
            Grp_Curve.Controls.Add(Btn_ResetView);
            Grp_Curve.Controls.Add(Cmb_Point);
            Grp_Curve.Location = new Point(20, 492);
            Grp_Curve.Name = "Grp_Curve";
            Grp_Curve.Size = new Size(980, 202);
            Grp_Curve.TabIndex = 5;
            Grp_Curve.TabStop = false;
            Grp_Curve.Text = "实时曲线";
            // 
            // Cmb_Point
            // 
            Cmb_Point.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Cmb_Point.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_Point.Location = new Point(12, 26);
            Cmb_Point.Name = "Cmb_Point";
            Cmb_Point.Size = new Size(260, 28);
            Cmb_Point.TabIndex = 0;
            // 
            // Btn_ResetView
            // 
            Btn_ResetView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Btn_ResetView.Location = new Point(868, 26);
            Btn_ResetView.Name = "Btn_ResetView";
            Btn_ResetView.Size = new Size(100, 28);
            Btn_ResetView.TabIndex = 2;
            Btn_ResetView.Text = "回位";
            Btn_ResetView.UseVisualStyleBackColor = true;
            Btn_ResetView.Click += Btn_ResetView_Click;
            // 
            // Plot_Realtime
            // 
            Plot_Realtime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Plot_Realtime.Location = new Point(12, 62);
            Plot_Realtime.Name = "Plot_Realtime";
            Plot_Realtime.Size = new Size(956, 128);
            Plot_Realtime.TabIndex = 1;
            // 
            // MonitorPage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Grp_Curve);
            Controls.Add(Grp_Alarm);
            Controls.Add(Panel_Devices);
            Controls.Add(Lable_AlarmCount);
            Name = "MonitorPage";
            Size = new Size(1020, 704);
            Grp_Alarm.ResumeLayout(false);
            Grp_Curve.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_Alarm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lable_AlarmCount;
        private FlowLayoutPanel Panel_Devices;
        private GroupBox Grp_Alarm;
        private DataGridView Dgv_Alarm;
        private DataGridViewTextBoxColumn Col_AlarmTime;
        private DataGridViewTextBoxColumn Col_AlarmDevice;
        private DataGridViewTextBoxColumn Col_AlarmPoint;
        private DataGridViewTextBoxColumn Col_AlarmText;
        private DataGridViewTextBoxColumn Col_AlarmState;
        private System.Windows.Forms.Timer Timer_Refresh;
        private GroupBox Grp_Curve;
        private ComboBox Cmb_Point;
        private Button Btn_ResetView;
        private ScottPlot.WinForms.FormsPlot Plot_Realtime;
    }
}
