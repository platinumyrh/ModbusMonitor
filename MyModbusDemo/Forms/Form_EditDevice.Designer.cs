namespace MyModbusDemo
{
    partial class Form_EditDevice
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
            label_name = new Label();
            Txt_Name = new TextBox();
            label_slave = new Label();
            Nud_Slave = new NumericUpDown();
            Btn_Ok = new Button();
            Btn_Cancel = new Button();
            ((System.ComponentModel.ISupportInitialize)Nud_Slave).BeginInit();
            SuspendLayout();
            //
            // label_name
            //
            label_name.AutoSize = true;
            label_name.Location = new Point(24, 28);
            label_name.Name = "label_name";
            label_name.Size = new Size(68, 20);
            label_name.TabIndex = 0;
            label_name.Text = "设备名：";
            //
            // Txt_Name
            //
            Txt_Name.Location = new Point(110, 24);
            Txt_Name.Name = "Txt_Name";
            Txt_Name.Size = new Size(240, 27);
            Txt_Name.TabIndex = 1;
            //
            // label_slave
            //
            label_slave.AutoSize = true;
            label_slave.Location = new Point(24, 68);
            label_slave.Name = "label_slave";
            label_slave.Size = new Size(68, 20);
            label_slave.TabIndex = 2;
            label_slave.Text = "从站号：";
            //
            // Nud_Slave
            //
            Nud_Slave.Location = new Point(110, 64);
            Nud_Slave.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
            Nud_Slave.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            Nud_Slave.Name = "Nud_Slave";
            Nud_Slave.Size = new Size(90, 27);
            Nud_Slave.TabIndex = 3;
            Nud_Slave.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // Btn_Ok
            //
            Btn_Ok.Location = new Point(24, 112);
            Btn_Ok.Name = "Btn_Ok";
            Btn_Ok.Size = new Size(92, 30);
            Btn_Ok.TabIndex = 4;
            Btn_Ok.Text = "保存";
            Btn_Ok.UseVisualStyleBackColor = true;
            Btn_Ok.Click += Btn_Ok_Click;
            //
            // Btn_Cancel
            //
            Btn_Cancel.Location = new Point(126, 112);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(92, 30);
            Btn_Cancel.TabIndex = 5;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            Btn_Cancel.Click += Btn_Cancel_Click;
            //
            // Form_EditDevice
            //
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(380, 160);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_Ok);
            Controls.Add(Nud_Slave);
            Controls.Add(label_slave);
            Controls.Add(Txt_Name);
            Controls.Add(label_name);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_EditDevice";
            StartPosition = FormStartPosition.CenterParent;
            Text = "修改设备";
            ((System.ComponentModel.ISupportInitialize)Nud_Slave).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_name;
        private TextBox Txt_Name;
        private Label label_slave;
        private NumericUpDown Nud_Slave;
        private Button Btn_Ok;
        private Button Btn_Cancel;
    }
}
