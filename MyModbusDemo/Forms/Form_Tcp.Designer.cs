namespace MyModbusDemo
{
    partial class Form_Tcp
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
            label_ip = new Label();
            Txt_Ip = new TextBox();
            label_port = new Label();
            Txt_Port = new TextBox();
            Btn_CreateMaster = new Button();
            SuspendLayout();
            // 
            // label_ip
            // 
            label_ip.AutoSize = true;
            label_ip.Location = new Point(24, 31);
            label_ip.Name = "label_ip";
            label_ip.Size = new Size(68, 20);
            label_ip.TabIndex = 0;
            label_ip.Text = "IP 地址：";
            // 
            // Txt_Ip
            // 
            Txt_Ip.Location = new Point(110, 27);
            Txt_Ip.Name = "Txt_Ip";
            Txt_Ip.Size = new Size(180, 27);
            Txt_Ip.TabIndex = 1;
            // 
            // label_port
            // 
            label_port.AutoSize = true;
            label_port.Location = new Point(24, 79);
            label_port.Name = "label_port";
            label_port.Size = new Size(68, 20);
            label_port.TabIndex = 2;
            label_port.Text = "端口号：";
            // 
            // Txt_Port
            // 
            Txt_Port.Location = new Point(110, 75);
            Txt_Port.Name = "Txt_Port";
            Txt_Port.Size = new Size(180, 27);
            Txt_Port.TabIndex = 3;
            // 
            // Btn_CreateMaster
            // 
            Btn_CreateMaster.Location = new Point(110, 127);
            Btn_CreateMaster.Name = "Btn_CreateMaster";
            Btn_CreateMaster.Size = new Size(92, 28);
            Btn_CreateMaster.TabIndex = 4;
            Btn_CreateMaster.Text = "创建主站";
            Btn_CreateMaster.UseVisualStyleBackColor = true;
            Btn_CreateMaster.Click += Btn_CreateMaster_Click;
            // 
            // Form_Tcp
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 190);
            Controls.Add(Btn_CreateMaster);
            Controls.Add(Txt_Port);
            Controls.Add(label_port);
            Controls.Add(Txt_Ip);
            Controls.Add(label_ip);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_Tcp";
            StartPosition = FormStartPosition.CenterParent;
            Text = "网口通信";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_ip;
        private TextBox Txt_Ip;
        private Label label_port;
        private TextBox Txt_Port;
        private Button Btn_CreateMaster;
    }
}
