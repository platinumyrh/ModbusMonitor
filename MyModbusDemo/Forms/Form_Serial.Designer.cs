namespace MyModbusDemo
{
    partial class Form_Serial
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
            label_port = new Label();
            Cmb_PortName = new ComboBox();
            label_baud = new Label();
            Cmb_BaudRate = new ComboBox();
            label_databits = new Label();
            Cmb_DataBits = new ComboBox();
            label_stopbits = new Label();
            Cmb_StopBits = new ComboBox();
            Btn_CreateMaster = new Button();
            SuspendLayout();
            // 
            // label_port
            // 
            label_port.AutoSize = true;
            label_port.Location = new Point(24, 31);
            label_port.Name = "label_port";
            label_port.Size = new Size(62, 20);
            label_port.TabIndex = 0;
            label_port.Text = "串口号：";
            // 
            // Cmb_PortName
            // 
            Cmb_PortName.FormattingEnabled = true;
            Cmb_PortName.Location = new Point(110, 27);
            Cmb_PortName.Name = "Cmb_PortName";
            Cmb_PortName.Size = new Size(180, 28);
            Cmb_PortName.TabIndex = 1;
            // 
            // label_baud
            // 
            label_baud.AutoSize = true;
            label_baud.Location = new Point(24, 79);
            label_baud.Name = "label_baud";
            label_baud.Size = new Size(62, 20);
            label_baud.TabIndex = 2;
            label_baud.Text = "波特率：";
            // 
            // Cmb_BaudRate
            // 
            Cmb_BaudRate.FormattingEnabled = true;
            Cmb_BaudRate.Items.AddRange(new object[] { "4800", "9600", "19200", "38400", "57600", "115200" });
            Cmb_BaudRate.Location = new Point(110, 75);
            Cmb_BaudRate.Name = "Cmb_BaudRate";
            Cmb_BaudRate.Size = new Size(180, 28);
            Cmb_BaudRate.TabIndex = 3;
            // 
            // label_databits
            // 
            label_databits.AutoSize = true;
            label_databits.Location = new Point(24, 127);
            label_databits.Name = "label_databits";
            label_databits.Size = new Size(62, 20);
            label_databits.TabIndex = 4;
            label_databits.Text = "数据位：";
            // 
            // Cmb_DataBits
            // 
            Cmb_DataBits.FormattingEnabled = true;
            Cmb_DataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            Cmb_DataBits.Location = new Point(110, 123);
            Cmb_DataBits.Name = "Cmb_DataBits";
            Cmb_DataBits.Size = new Size(180, 28);
            Cmb_DataBits.TabIndex = 5;
            // 
            // label_stopbits
            // 
            label_stopbits.AutoSize = true;
            label_stopbits.Location = new Point(24, 175);
            label_stopbits.Name = "label_stopbits";
            label_stopbits.Size = new Size(62, 20);
            label_stopbits.TabIndex = 6;
            label_stopbits.Text = "停止位：";
            // 
            // Cmb_StopBits
            // 
            Cmb_StopBits.FormattingEnabled = true;
            Cmb_StopBits.Items.AddRange(new object[] { "1", "1.5", "2" });
            Cmb_StopBits.Location = new Point(110, 171);
            Cmb_StopBits.Name = "Cmb_StopBits";
            Cmb_StopBits.Size = new Size(180, 28);
            Cmb_StopBits.TabIndex = 7;
            // 
            // Btn_CreateMaster
            // 
            Btn_CreateMaster.Location = new Point(110, 223);
            Btn_CreateMaster.Name = "Btn_CreateMaster";
            Btn_CreateMaster.Size = new Size(92, 28);
            Btn_CreateMaster.TabIndex = 8;
            Btn_CreateMaster.Text = "创建主站";
            Btn_CreateMaster.UseVisualStyleBackColor = true;
            Btn_CreateMaster.Click += Btn_CreateMaster_Click;
            // 
            // Form_Serial
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 280);
            Controls.Add(Btn_CreateMaster);
            Controls.Add(Cmb_StopBits);
            Controls.Add(label_stopbits);
            Controls.Add(Cmb_DataBits);
            Controls.Add(label_databits);
            Controls.Add(Cmb_BaudRate);
            Controls.Add(label_baud);
            Controls.Add(Cmb_PortName);
            Controls.Add(label_port);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_Serial";
            StartPosition = FormStartPosition.CenterParent;
            Text = "串口通信";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_port;
        private ComboBox Cmb_PortName;
        private Label label_baud;
        private ComboBox Cmb_BaudRate;
        private Label label_databits;
        private ComboBox Cmb_DataBits;
        private Label label_stopbits;
        private ComboBox Cmb_StopBits;
        private Button Btn_CreateMaster;
    }
}
