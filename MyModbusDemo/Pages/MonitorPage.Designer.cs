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
            Grp_Pump1 = new GroupBox();
            Lable_P1_SpeedValue = new Label();
            Lable_P1_Speed = new Label();
            Lable_P1_TempValue = new Label();
            Lable_P1_Temp = new Label();
            Lable_P1_FlowValue = new Label();
            Lable_P1_Flow = new Label();
            Lable_P1_PressureValue = new Label();
            Lable_P1_Pressure = new Label();
            Lable_Pump1Status = new Label();
            Grp_Pump2 = new GroupBox();
            Lable_P2_SpeedValue = new Label();
            Lable_P2_Speed = new Label();
            Lable_P2_TempValue = new Label();
            Lable_P2_Temp = new Label();
            Lable_P2_FlowValue = new Label();
            Lable_P2_Flow = new Label();
            Lable_P2_PressureValue = new Label();
            Lable_P2_Pressure = new Label();
            Lable_Pump2Status = new Label();
            Grp_Tank = new GroupBox();
            Lable_TankLimit = new Label();
            Lable_Tank_TempValue = new Label();
            Lable_Tank_Temp = new Label();
            Lable_Tank_LevelValue = new Label();
            Lable_Tank_Level = new Label();
            Lable_TankStatus = new Label();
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
            Plot_Realtime = new ScottPlot.WinForms.FormsPlot();
            Grp_Pump1.SuspendLayout();
            Grp_Pump2.SuspendLayout();
            Grp_Tank.SuspendLayout();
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
            // Grp_Pump1
            // 
            Grp_Pump1.BackColor = Color.White;
            Grp_Pump1.Controls.Add(Lable_P1_SpeedValue);
            Grp_Pump1.Controls.Add(Lable_P1_Speed);
            Grp_Pump1.Controls.Add(Lable_P1_TempValue);
            Grp_Pump1.Controls.Add(Lable_P1_Temp);
            Grp_Pump1.Controls.Add(Lable_P1_FlowValue);
            Grp_Pump1.Controls.Add(Lable_P1_Flow);
            Grp_Pump1.Controls.Add(Lable_P1_PressureValue);
            Grp_Pump1.Controls.Add(Lable_P1_Pressure);
            Grp_Pump1.Controls.Add(Lable_Pump1Status);
            Grp_Pump1.Location = new Point(20, 42);
            Grp_Pump1.Name = "Grp_Pump1";
            Grp_Pump1.Size = new Size(300, 170);
            Grp_Pump1.TabIndex = 1;
            Grp_Pump1.TabStop = false;
            Grp_Pump1.Text = "1#水泵";
            // 
            // Lable_P1_SpeedValue
            // 
            Lable_P1_SpeedValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P1_SpeedValue.Location = new Point(108, 138);
            Lable_P1_SpeedValue.Name = "Lable_P1_SpeedValue";
            Lable_P1_SpeedValue.Size = new Size(180, 28);
            Lable_P1_SpeedValue.TabIndex = 8;
            Lable_P1_SpeedValue.Text = "-- rpm";
            Lable_P1_SpeedValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P1_Speed
            // 
            Lable_P1_Speed.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P1_Speed.Location = new Point(12, 140);
            Lable_P1_Speed.Name = "Lable_P1_Speed";
            Lable_P1_Speed.Size = new Size(90, 22);
            Lable_P1_Speed.TabIndex = 7;
            Lable_P1_Speed.Text = "转速";
            // 
            // Lable_P1_TempValue
            // 
            Lable_P1_TempValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P1_TempValue.Location = new Point(108, 108);
            Lable_P1_TempValue.Name = "Lable_P1_TempValue";
            Lable_P1_TempValue.Size = new Size(180, 28);
            Lable_P1_TempValue.TabIndex = 6;
            Lable_P1_TempValue.Text = "-- ℃";
            Lable_P1_TempValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P1_Temp
            // 
            Lable_P1_Temp.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P1_Temp.Location = new Point(12, 110);
            Lable_P1_Temp.Name = "Lable_P1_Temp";
            Lable_P1_Temp.Size = new Size(90, 22);
            Lable_P1_Temp.TabIndex = 5;
            Lable_P1_Temp.Text = "电机温度";
            // 
            // Lable_P1_FlowValue
            // 
            Lable_P1_FlowValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P1_FlowValue.Location = new Point(108, 78);
            Lable_P1_FlowValue.Name = "Lable_P1_FlowValue";
            Lable_P1_FlowValue.Size = new Size(180, 28);
            Lable_P1_FlowValue.TabIndex = 4;
            Lable_P1_FlowValue.Text = "-- m³/h";
            Lable_P1_FlowValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P1_Flow
            // 
            Lable_P1_Flow.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P1_Flow.Location = new Point(12, 80);
            Lable_P1_Flow.Name = "Lable_P1_Flow";
            Lable_P1_Flow.Size = new Size(90, 22);
            Lable_P1_Flow.TabIndex = 3;
            Lable_P1_Flow.Text = "瞬时流量";
            // 
            // Lable_P1_PressureValue
            // 
            Lable_P1_PressureValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P1_PressureValue.Location = new Point(108, 48);
            Lable_P1_PressureValue.Name = "Lable_P1_PressureValue";
            Lable_P1_PressureValue.Size = new Size(180, 28);
            Lable_P1_PressureValue.TabIndex = 2;
            Lable_P1_PressureValue.Text = "-- MPa";
            Lable_P1_PressureValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P1_Pressure
            // 
            Lable_P1_Pressure.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P1_Pressure.Location = new Point(12, 50);
            Lable_P1_Pressure.Name = "Lable_P1_Pressure";
            Lable_P1_Pressure.Size = new Size(90, 22);
            Lable_P1_Pressure.TabIndex = 1;
            Lable_P1_Pressure.Text = "出口压力";
            // 
            // Lable_Pump1Status
            // 
            Lable_Pump1Status.BackColor = Color.FromArgb(148, 163, 184);
            Lable_Pump1Status.ForeColor = Color.White;
            Lable_Pump1Status.Location = new Point(196, 18);
            Lable_Pump1Status.Name = "Lable_Pump1Status";
            Lable_Pump1Status.Size = new Size(92, 24);
            Lable_Pump1Status.TabIndex = 0;
            Lable_Pump1Status.Text = "离线";
            Lable_Pump1Status.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Grp_Pump2
            // 
            Grp_Pump2.BackColor = Color.White;
            Grp_Pump2.Controls.Add(Lable_P2_SpeedValue);
            Grp_Pump2.Controls.Add(Lable_P2_Speed);
            Grp_Pump2.Controls.Add(Lable_P2_TempValue);
            Grp_Pump2.Controls.Add(Lable_P2_Temp);
            Grp_Pump2.Controls.Add(Lable_P2_FlowValue);
            Grp_Pump2.Controls.Add(Lable_P2_Flow);
            Grp_Pump2.Controls.Add(Lable_P2_PressureValue);
            Grp_Pump2.Controls.Add(Lable_P2_Pressure);
            Grp_Pump2.Controls.Add(Lable_Pump2Status);
            Grp_Pump2.Location = new Point(340, 42);
            Grp_Pump2.Name = "Grp_Pump2";
            Grp_Pump2.Size = new Size(300, 170);
            Grp_Pump2.TabIndex = 2;
            Grp_Pump2.TabStop = false;
            Grp_Pump2.Text = "2#水泵";
            // 
            // Lable_P2_SpeedValue
            // 
            Lable_P2_SpeedValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P2_SpeedValue.Location = new Point(108, 138);
            Lable_P2_SpeedValue.Name = "Lable_P2_SpeedValue";
            Lable_P2_SpeedValue.Size = new Size(180, 28);
            Lable_P2_SpeedValue.TabIndex = 8;
            Lable_P2_SpeedValue.Text = "-- rpm";
            Lable_P2_SpeedValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P2_Speed
            // 
            Lable_P2_Speed.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P2_Speed.Location = new Point(12, 140);
            Lable_P2_Speed.Name = "Lable_P2_Speed";
            Lable_P2_Speed.Size = new Size(90, 22);
            Lable_P2_Speed.TabIndex = 7;
            Lable_P2_Speed.Text = "转速";
            // 
            // Lable_P2_TempValue
            // 
            Lable_P2_TempValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P2_TempValue.Location = new Point(108, 108);
            Lable_P2_TempValue.Name = "Lable_P2_TempValue";
            Lable_P2_TempValue.Size = new Size(180, 28);
            Lable_P2_TempValue.TabIndex = 6;
            Lable_P2_TempValue.Text = "-- ℃";
            Lable_P2_TempValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P2_Temp
            // 
            Lable_P2_Temp.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P2_Temp.Location = new Point(12, 110);
            Lable_P2_Temp.Name = "Lable_P2_Temp";
            Lable_P2_Temp.Size = new Size(90, 22);
            Lable_P2_Temp.TabIndex = 5;
            Lable_P2_Temp.Text = "电机温度";
            // 
            // Lable_P2_FlowValue
            // 
            Lable_P2_FlowValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P2_FlowValue.Location = new Point(108, 78);
            Lable_P2_FlowValue.Name = "Lable_P2_FlowValue";
            Lable_P2_FlowValue.Size = new Size(180, 28);
            Lable_P2_FlowValue.TabIndex = 4;
            Lable_P2_FlowValue.Text = "-- m³/h";
            Lable_P2_FlowValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P2_Flow
            // 
            Lable_P2_Flow.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P2_Flow.Location = new Point(12, 80);
            Lable_P2_Flow.Name = "Lable_P2_Flow";
            Lable_P2_Flow.Size = new Size(90, 22);
            Lable_P2_Flow.TabIndex = 3;
            Lable_P2_Flow.Text = "瞬时流量";
            // 
            // Lable_P2_PressureValue
            // 
            Lable_P2_PressureValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_P2_PressureValue.Location = new Point(108, 48);
            Lable_P2_PressureValue.Name = "Lable_P2_PressureValue";
            Lable_P2_PressureValue.Size = new Size(180, 28);
            Lable_P2_PressureValue.TabIndex = 2;
            Lable_P2_PressureValue.Text = "-- MPa";
            Lable_P2_PressureValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_P2_Pressure
            // 
            Lable_P2_Pressure.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_P2_Pressure.Location = new Point(12, 50);
            Lable_P2_Pressure.Name = "Lable_P2_Pressure";
            Lable_P2_Pressure.Size = new Size(90, 22);
            Lable_P2_Pressure.TabIndex = 1;
            Lable_P2_Pressure.Text = "出口压力";
            // 
            // Lable_Pump2Status
            // 
            Lable_Pump2Status.BackColor = Color.FromArgb(148, 163, 184);
            Lable_Pump2Status.ForeColor = Color.White;
            Lable_Pump2Status.Location = new Point(196, 18);
            Lable_Pump2Status.Name = "Lable_Pump2Status";
            Lable_Pump2Status.Size = new Size(92, 24);
            Lable_Pump2Status.TabIndex = 0;
            Lable_Pump2Status.Text = "离线";
            Lable_Pump2Status.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Grp_Tank
            // 
            Grp_Tank.BackColor = Color.White;
            Grp_Tank.Controls.Add(Lable_TankLimit);
            Grp_Tank.Controls.Add(Lable_Tank_TempValue);
            Grp_Tank.Controls.Add(Lable_Tank_Temp);
            Grp_Tank.Controls.Add(Lable_Tank_LevelValue);
            Grp_Tank.Controls.Add(Lable_Tank_Level);
            Grp_Tank.Controls.Add(Lable_TankStatus);
            Grp_Tank.Location = new Point(660, 42);
            Grp_Tank.Name = "Grp_Tank";
            Grp_Tank.Size = new Size(300, 170);
            Grp_Tank.TabIndex = 3;
            Grp_Tank.TabStop = false;
            Grp_Tank.Text = "水池液位";
            // 
            // Lable_TankLimit
            // 
            Lable_TankLimit.ForeColor = Color.FromArgb(148, 163, 184);
            Lable_TankLimit.Location = new Point(12, 130);
            Lable_TankLimit.Name = "Lable_TankLimit";
            Lable_TankLimit.Size = new Size(276, 22);
            Lable_TankLimit.TabIndex = 5;
            Lable_TankLimit.Text = "报警阈值：低 1.00 m / 高 4.50 m";
            // 
            // Lable_Tank_TempValue
            // 
            Lable_Tank_TempValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_Tank_TempValue.Location = new Point(108, 78);
            Lable_Tank_TempValue.Name = "Lable_Tank_TempValue";
            Lable_Tank_TempValue.Size = new Size(180, 28);
            Lable_Tank_TempValue.TabIndex = 4;
            Lable_Tank_TempValue.Text = "-- ℃";
            Lable_Tank_TempValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_Tank_Temp
            // 
            Lable_Tank_Temp.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_Tank_Temp.Location = new Point(12, 80);
            Lable_Tank_Temp.Name = "Lable_Tank_Temp";
            Lable_Tank_Temp.Size = new Size(90, 22);
            Lable_Tank_Temp.TabIndex = 3;
            Lable_Tank_Temp.Text = "水温";
            // 
            // Lable_Tank_LevelValue
            // 
            Lable_Tank_LevelValue.Font = new Font("微软雅黑", 13F, FontStyle.Bold);
            Lable_Tank_LevelValue.Location = new Point(108, 48);
            Lable_Tank_LevelValue.Name = "Lable_Tank_LevelValue";
            Lable_Tank_LevelValue.Size = new Size(180, 28);
            Lable_Tank_LevelValue.TabIndex = 2;
            Lable_Tank_LevelValue.Text = "-- m";
            Lable_Tank_LevelValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Lable_Tank_Level
            // 
            Lable_Tank_Level.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_Tank_Level.Location = new Point(12, 50);
            Lable_Tank_Level.Name = "Lable_Tank_Level";
            Lable_Tank_Level.Size = new Size(90, 22);
            Lable_Tank_Level.TabIndex = 1;
            Lable_Tank_Level.Text = "液位";
            // 
            // Lable_TankStatus
            // 
            Lable_TankStatus.BackColor = Color.FromArgb(148, 163, 184);
            Lable_TankStatus.ForeColor = Color.White;
            Lable_TankStatus.Location = new Point(196, 18);
            Lable_TankStatus.Name = "Lable_TankStatus";
            Lable_TankStatus.Size = new Size(92, 24);
            Lable_TankStatus.TabIndex = 0;
            Lable_TankStatus.Text = "离线";
            Lable_TankStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Grp_Alarm
            // 
            Grp_Alarm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Grp_Alarm.BackColor = Color.White;
            Grp_Alarm.Controls.Add(Dgv_Alarm);
            Grp_Alarm.Location = new Point(20, 228);
            Grp_Alarm.Name = "Grp_Alarm";
            Grp_Alarm.Size = new Size(980, 200);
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
            Dgv_Alarm.Size = new Size(956, 164);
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
            Grp_Curve.Controls.Add(Cmb_Point);
            Grp_Curve.Location = new Point(20, 438);
            Grp_Curve.Name = "Grp_Curve";
            Grp_Curve.Size = new Size(980, 256);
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
            // Plot_Realtime
            // 
            Plot_Realtime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Plot_Realtime.Location = new Point(12, 62);
            Plot_Realtime.Name = "Plot_Realtime";
            Plot_Realtime.Size = new Size(956, 182);
            Plot_Realtime.TabIndex = 1;
            // 
            // MonitorPage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(Grp_Curve);
            Controls.Add(Grp_Alarm);
            Controls.Add(Grp_Tank);
            Controls.Add(Grp_Pump2);
            Controls.Add(Grp_Pump1);
            Controls.Add(Lable_AlarmCount);
            Name = "MonitorPage";
            Size = new Size(1020, 704);
            Grp_Pump1.ResumeLayout(false);
            Grp_Pump2.ResumeLayout(false);
            Grp_Tank.ResumeLayout(false);
            Grp_Alarm.ResumeLayout(false);
            Grp_Curve.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Dgv_Alarm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lable_AlarmCount;
        private GroupBox Grp_Pump1;
        private Label Lable_P1_SpeedValue;
        private Label Lable_P1_Speed;
        private Label Lable_P1_TempValue;
        private Label Lable_P1_Temp;
        private Label Lable_P1_FlowValue;
        private Label Lable_P1_Flow;
        private Label Lable_P1_PressureValue;
        private Label Lable_P1_Pressure;
        private Label Lable_Pump1Status;
        private GroupBox Grp_Pump2;
        private Label Lable_P2_SpeedValue;
        private Label Lable_P2_Speed;
        private Label Lable_P2_TempValue;
        private Label Lable_P2_Temp;
        private Label Lable_P2_FlowValue;
        private Label Lable_P2_Flow;
        private Label Lable_P2_PressureValue;
        private Label Lable_P2_Pressure;
        private Label Lable_Pump2Status;
        private GroupBox Grp_Tank;
        private Label Lable_TankLimit;
        private Label Lable_Tank_TempValue;
        private Label Lable_Tank_Temp;
        private Label Lable_Tank_LevelValue;
        private Label Lable_Tank_Level;
        private Label Lable_TankStatus;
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
        private ScottPlot.WinForms.FormsPlot Plot_Realtime;
    }
}
