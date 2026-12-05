namespace MyModbusDemo
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            Panel_Nav = new Panel();
            Lable_NavVersion = new Label();
            Btn_NavUser = new Button();
            Btn_NavDevice = new Button();
            Btn_NavAlarm = new Button();
            Btn_NavLog = new Button();
            Btn_NavCurve = new Button();
            Btn_NavMonitor = new Button();
            Lable_NavTitle = new Label();
            Panel_Pages = new Panel();
            Uc_User = new UserManagePage();
            Uc_Device = new DeviceManagePage();
            Uc_Alarm = new AlarmHistoryPage();
            Uc_Curve = new CurvePage();
            Uc_Log = new LogPage();
            Uc_Monitor = new MonitorPage();
            Panel_TopBar = new Panel();
            Lable_LastTime = new Label();
            Lable_ConnStatus = new Label();
            Btn_Disconnect = new Button();
            Btn_CreateMaster = new Button();
            Cmb_ChooseMethod = new ComboBox();
            Lable_ConnCaption = new Label();
            Timer_Status = new System.Windows.Forms.Timer(components);
            Panel_Nav.SuspendLayout();
            Panel_Pages.SuspendLayout();
            Panel_TopBar.SuspendLayout();
            SuspendLayout();
            // 
            // Panel_Nav
            // 
            Panel_Nav.BackColor = Color.FromArgb(30, 41, 59);
            Panel_Nav.Controls.Add(Lable_NavVersion);
            Panel_Nav.Controls.Add(Btn_NavUser);
            Panel_Nav.Controls.Add(Btn_NavDevice);
            Panel_Nav.Controls.Add(Btn_NavAlarm);
            Panel_Nav.Controls.Add(Btn_NavLog);
            Panel_Nav.Controls.Add(Btn_NavCurve);
            Panel_Nav.Controls.Add(Btn_NavMonitor);
            Panel_Nav.Controls.Add(Lable_NavTitle);
            Panel_Nav.Dock = DockStyle.Left;
            Panel_Nav.Location = new Point(0, 0);
            Panel_Nav.Name = "Panel_Nav";
            Panel_Nav.Size = new Size(180, 892);
            Panel_Nav.TabIndex = 0;
            // 
            // Lable_NavVersion
            // 
            Lable_NavVersion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Lable_NavVersion.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_NavVersion.Location = new Point(0, 852);
            Lable_NavVersion.Name = "Lable_NavVersion";
            Lable_NavVersion.Size = new Size(180, 24);
            Lable_NavVersion.TabIndex = 3;
            Lable_NavVersion.Text = "v1.0 演示版";
            Lable_NavVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Btn_NavDevice
            // 
            Btn_NavDevice.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavDevice.FlatAppearance.BorderSize = 0;
            Btn_NavDevice.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavDevice.FlatStyle = FlatStyle.Flat;
            Btn_NavDevice.Font = new Font("微软雅黑", 10.5F);
            Btn_NavDevice.ForeColor = Color.WhiteSmoke;
            Btn_NavDevice.Location = new Point(0, 268);
            Btn_NavDevice.Name = "Btn_NavDevice";
            Btn_NavDevice.Padding = new Padding(28, 0, 0, 0);
            Btn_NavDevice.Size = new Size(180, 46);
            Btn_NavDevice.TabIndex = 5;
            Btn_NavDevice.Text = "设备管理";
            Btn_NavDevice.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavDevice.UseVisualStyleBackColor = false;
            Btn_NavDevice.Click += Btn_NavDevice_Click;
            // 
            // Btn_NavUser
            // 
            Btn_NavUser.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavUser.FlatAppearance.BorderSize = 0;
            Btn_NavUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavUser.FlatStyle = FlatStyle.Flat;
            Btn_NavUser.Font = new Font("微软雅黑", 10.5F);
            Btn_NavUser.ForeColor = Color.WhiteSmoke;
            Btn_NavUser.Location = new Point(0, 314);
            Btn_NavUser.Name = "Btn_NavUser";
            Btn_NavUser.Padding = new Padding(28, 0, 0, 0);
            Btn_NavUser.Size = new Size(180, 46);
            Btn_NavUser.TabIndex = 6;
            Btn_NavUser.Text = "用户管理";
            Btn_NavUser.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavUser.UseVisualStyleBackColor = false;
            Btn_NavUser.Click += Btn_NavUser_Click;
            // 
            // Btn_NavAlarm
            // 
            Btn_NavAlarm.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavAlarm.FlatAppearance.BorderSize = 0;
            Btn_NavAlarm.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavAlarm.FlatStyle = FlatStyle.Flat;
            Btn_NavAlarm.Font = new Font("微软雅黑", 10.5F);
            Btn_NavAlarm.ForeColor = Color.WhiteSmoke;
            Btn_NavAlarm.Location = new Point(0, 176);
            Btn_NavAlarm.Name = "Btn_NavAlarm";
            Btn_NavAlarm.Padding = new Padding(28, 0, 0, 0);
            Btn_NavAlarm.Size = new Size(180, 46);
            Btn_NavAlarm.TabIndex = 3;
            Btn_NavAlarm.Text = "报警记录";
            Btn_NavAlarm.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavAlarm.UseVisualStyleBackColor = false;
            Btn_NavAlarm.Click += Btn_NavAlarm_Click;
            // 
            // Btn_NavLog
            // 
            Btn_NavLog.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavLog.FlatAppearance.BorderSize = 0;
            Btn_NavLog.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavLog.FlatStyle = FlatStyle.Flat;
            Btn_NavLog.Font = new Font("微软雅黑", 10.5F);
            Btn_NavLog.ForeColor = Color.WhiteSmoke;
            Btn_NavLog.Location = new Point(0, 222);
            Btn_NavLog.Name = "Btn_NavLog";
            Btn_NavLog.Padding = new Padding(28, 0, 0, 0);
            Btn_NavLog.Size = new Size(180, 46);
            Btn_NavLog.TabIndex = 4;
            Btn_NavLog.Text = "日志查询";
            Btn_NavLog.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavLog.UseVisualStyleBackColor = false;
            Btn_NavLog.Click += Btn_NavLog_Click;
            // 
            // Btn_NavCurve
            // 
            Btn_NavCurve.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavCurve.FlatAppearance.BorderSize = 0;
            Btn_NavCurve.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavCurve.FlatStyle = FlatStyle.Flat;
            Btn_NavCurve.Font = new Font("微软雅黑", 10.5F);
            Btn_NavCurve.ForeColor = Color.WhiteSmoke;
            Btn_NavCurve.Location = new Point(0, 130);
            Btn_NavCurve.Name = "Btn_NavCurve";
            Btn_NavCurve.Padding = new Padding(28, 0, 0, 0);
            Btn_NavCurve.Size = new Size(180, 46);
            Btn_NavCurve.TabIndex = 2;
            Btn_NavCurve.Text = "历史曲线";
            Btn_NavCurve.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavCurve.UseVisualStyleBackColor = false;
            Btn_NavCurve.Click += Btn_NavCurve_Click;
            // 
            // Btn_NavMonitor
            // 
            Btn_NavMonitor.BackColor = Color.FromArgb(51, 65, 85);
            Btn_NavMonitor.FlatAppearance.BorderSize = 0;
            Btn_NavMonitor.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            Btn_NavMonitor.FlatStyle = FlatStyle.Flat;
            Btn_NavMonitor.Font = new Font("微软雅黑", 10.5F);
            Btn_NavMonitor.ForeColor = Color.WhiteSmoke;
            Btn_NavMonitor.Location = new Point(0, 84);
            Btn_NavMonitor.Name = "Btn_NavMonitor";
            Btn_NavMonitor.Padding = new Padding(28, 0, 0, 0);
            Btn_NavMonitor.Size = new Size(180, 46);
            Btn_NavMonitor.TabIndex = 1;
            Btn_NavMonitor.Text = "运行监控";
            Btn_NavMonitor.TextAlign = ContentAlignment.MiddleLeft;
            Btn_NavMonitor.UseVisualStyleBackColor = false;
            Btn_NavMonitor.Click += Btn_NavMonitor_Click;
            // 
            // Lable_NavTitle
            // 
            Lable_NavTitle.Font = new Font("微软雅黑", 15F, FontStyle.Bold);
            Lable_NavTitle.ForeColor = Color.White;
            Lable_NavTitle.Location = new Point(0, 0);
            Lable_NavTitle.Name = "Lable_NavTitle";
            Lable_NavTitle.Size = new Size(180, 72);
            Lable_NavTitle.TabIndex = 0;
            Lable_NavTitle.Text = "数据采集监控";
            Lable_NavTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Panel_Pages
            // 
            Panel_Pages.Controls.Add(Uc_User);
            Panel_Pages.Controls.Add(Uc_Device);
            Panel_Pages.Controls.Add(Uc_Alarm);
            Panel_Pages.Controls.Add(Uc_Curve);
            Panel_Pages.Controls.Add(Uc_Log);
            Panel_Pages.Controls.Add(Uc_Monitor);
            Panel_Pages.Controls.Add(Panel_TopBar);
            Panel_Pages.Dock = DockStyle.Fill;
            Panel_Pages.Location = new Point(180, 0);
            Panel_Pages.Name = "Panel_Pages";
            Panel_Pages.Size = new Size(1359, 892);
            Panel_Pages.TabIndex = 1;
            // 
            // Uc_User
            // 
            Uc_User.BackColor = Color.FromArgb(243, 244, 246);
            Uc_User.Dock = DockStyle.Fill;
            Uc_User.Location = new Point(0, 56);
            Uc_User.Name = "Uc_User";
            Uc_User.Size = new Size(1359, 836);
            Uc_User.TabIndex = 6;
            Uc_User.Visible = false;
            // 
            // Uc_Device
            // 
            Uc_Device.BackColor = Color.FromArgb(243, 244, 246);
            Uc_Device.Dock = DockStyle.Fill;
            Uc_Device.Location = new Point(0, 56);
            Uc_Device.Name = "Uc_Device";
            Uc_Device.Size = new Size(1359, 836);
            Uc_Device.TabIndex = 5;
            Uc_Device.Visible = false;
            // 
            // Uc_Alarm
            // 
            Uc_Alarm.BackColor = Color.FromArgb(243, 244, 246);
            Uc_Alarm.Dock = DockStyle.Fill;
            Uc_Alarm.Location = new Point(0, 56);
            Uc_Alarm.Name = "Uc_Alarm";
            Uc_Alarm.Size = new Size(1359, 836);
            Uc_Alarm.TabIndex = 4;
            Uc_Alarm.Visible = false;
            // 
            // Uc_Curve
            // 
            Uc_Curve.BackColor = Color.FromArgb(243, 244, 246);
            Uc_Curve.Dock = DockStyle.Fill;
            Uc_Curve.Location = new Point(0, 56);
            Uc_Curve.Name = "Uc_Curve";
            Uc_Curve.Size = new Size(1359, 836);
            Uc_Curve.TabIndex = 3;
            Uc_Curve.Visible = false;
            // 
            // Uc_Log
            // 
            Uc_Log.BackColor = Color.FromArgb(243, 244, 246);
            Uc_Log.Dock = DockStyle.Fill;
            Uc_Log.Location = new Point(0, 56);
            Uc_Log.Name = "Uc_Log";
            Uc_Log.Size = new Size(1359, 836);
            Uc_Log.TabIndex = 2;
            Uc_Log.Visible = false;
            // 
            // Uc_Monitor
            // 
            Uc_Monitor.BackColor = Color.FromArgb(243, 244, 246);
            Uc_Monitor.Dock = DockStyle.Fill;
            Uc_Monitor.Location = new Point(0, 56);
            Uc_Monitor.Name = "Uc_Monitor";
            Uc_Monitor.Size = new Size(1359, 836);
            Uc_Monitor.TabIndex = 1;
            // 
            // Panel_TopBar
            // 
            Panel_TopBar.BackColor = Color.White;
            Panel_TopBar.Controls.Add(Lable_LastTime);
            Panel_TopBar.Controls.Add(Lable_ConnStatus);
            Panel_TopBar.Controls.Add(Btn_Disconnect);
            Panel_TopBar.Controls.Add(Btn_CreateMaster);
            Panel_TopBar.Controls.Add(Cmb_ChooseMethod);
            Panel_TopBar.Controls.Add(Lable_ConnCaption);
            Panel_TopBar.Dock = DockStyle.Top;
            Panel_TopBar.Location = new Point(0, 0);
            Panel_TopBar.Name = "Panel_TopBar";
            Panel_TopBar.Size = new Size(1359, 56);
            Panel_TopBar.TabIndex = 0;
            // 
            // Lable_LastTime
            // 
            Lable_LastTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Lable_LastTime.AutoSize = true;
            Lable_LastTime.ForeColor = Color.FromArgb(100, 116, 139);
            Lable_LastTime.Location = new Point(1199, 18);
            Lable_LastTime.Name = "Lable_LastTime";
            Lable_LastTime.Size = new Size(128, 20);
            Lable_LastTime.TabIndex = 5;
            Lable_LastTime.Text = "最近采集：--:--:--";
            // 
            // Lable_ConnStatus
            // 
            Lable_ConnStatus.AutoSize = true;
            Lable_ConnStatus.Location = new Point(462, 18);
            Lable_ConnStatus.Name = "Lable_ConnStatus";
            Lable_ConnStatus.Size = new Size(54, 20);
            Lable_ConnStatus.TabIndex = 4;
            Lable_ConnStatus.Text = "未连接";
            // 
            // Btn_Disconnect
            // 
            Btn_Disconnect.Location = new Point(348, 13);
            Btn_Disconnect.Name = "Btn_Disconnect";
            Btn_Disconnect.Size = new Size(96, 32);
            Btn_Disconnect.TabIndex = 3;
            Btn_Disconnect.Text = "断开";
            Btn_Disconnect.UseVisualStyleBackColor = true;
            Btn_Disconnect.Click += Btn_Disconnect_Click;
            // 
            // Btn_CreateMaster
            // 
            Btn_CreateMaster.Location = new Point(240, 13);
            Btn_CreateMaster.Name = "Btn_CreateMaster";
            Btn_CreateMaster.Size = new Size(96, 32);
            Btn_CreateMaster.TabIndex = 2;
            Btn_CreateMaster.Text = "创建主站";
            Btn_CreateMaster.UseVisualStyleBackColor = true;
            Btn_CreateMaster.Click += Btn_CreateMaster_Click;
            // 
            // Cmb_ChooseMethod
            // 
            Cmb_ChooseMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_ChooseMethod.FormattingEnabled = true;
            Cmb_ChooseMethod.Items.AddRange(new object[] { "网口通信", "串口通信" });
            Cmb_ChooseMethod.Location = new Point(92, 15);
            Cmb_ChooseMethod.Name = "Cmb_ChooseMethod";
            Cmb_ChooseMethod.Size = new Size(130, 28);
            Cmb_ChooseMethod.TabIndex = 1;
            // 
            // Lable_ConnCaption
            // 
            Lable_ConnCaption.AutoSize = true;
            Lable_ConnCaption.Location = new Point(16, 18);
            Lable_ConnCaption.Name = "Lable_ConnCaption";
            Lable_ConnCaption.Size = new Size(73, 20);
            Lable_ConnCaption.TabIndex = 0;
            Lable_ConnCaption.Text = "通信方式:";
            // 
            // Timer_Status
            // 
            Timer_Status.Interval = 1000;
            Timer_Status.Tick += Timer_Status_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1539, 892);
            Controls.Add(Panel_Pages);
            Controls.Add(Panel_Nav);
            MinimumSize = new Size(1040, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modbus 数据采集系统";
            FormClosing += MainForm_FormClosing;
            Panel_Nav.ResumeLayout(false);
            Panel_Pages.ResumeLayout(false);
            Panel_TopBar.ResumeLayout(false);
            Panel_TopBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel Panel_Nav;
        private Label Lable_NavVersion;
        private Button Btn_NavUser;
        private Button Btn_NavDevice;
        private Button Btn_NavAlarm;
        private Button Btn_NavLog;
        private Button Btn_NavCurve;
        private Button Btn_NavMonitor;
        private Label Lable_NavTitle;
        private Panel Panel_Pages;
        private UserManagePage Uc_User;
        private DeviceManagePage Uc_Device;
        private AlarmHistoryPage Uc_Alarm;
        private CurvePage Uc_Curve;
        private LogPage Uc_Log;
        private MonitorPage Uc_Monitor;
        private Panel Panel_TopBar;
        private Label Lable_LastTime;
        private Label Lable_ConnStatus;
        private Button Btn_Disconnect;
        private Button Btn_CreateMaster;
        private ComboBox Cmb_ChooseMethod;
        private Label Lable_ConnCaption;
        private System.Windows.Forms.Timer Timer_Status;
    }
}
