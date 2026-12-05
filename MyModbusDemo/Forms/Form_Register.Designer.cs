namespace MyModbusDemo
{
    partial class Form_Register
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Lable_User = new Label();
            Txt_User = new TextBox();
            Lable_Pwd = new Label();
            Txt_Pwd = new TextBox();
            Lable_Pwd2 = new Label();
            Txt_Pwd2 = new TextBox();
            Btn_Register = new Button();
            Btn_Cancel = new Button();
            SuspendLayout();
            // 
            // Lable_User
            // 
            Lable_User.AutoSize = true;
            Lable_User.Location = new Point(24, 31);
            Lable_User.Name = "Lable_User";
            Lable_User.Size = new Size(68, 20);
            Lable_User.TabIndex = 0;
            Lable_User.Text = "用户名：";
            // 
            // Txt_User
            // 
            Txt_User.Location = new Point(126, 27);
            Txt_User.Name = "Txt_User";
            Txt_User.Size = new Size(190, 27);
            Txt_User.TabIndex = 1;
            // 
            // Lable_Pwd
            // 
            Lable_Pwd.AutoSize = true;
            Lable_Pwd.Location = new Point(24, 79);
            Lable_Pwd.Name = "Lable_Pwd";
            Lable_Pwd.Size = new Size(48, 20);
            Lable_Pwd.TabIndex = 2;
            Lable_Pwd.Text = "密码：";
            // 
            // Txt_Pwd
            // 
            Txt_Pwd.Location = new Point(126, 75);
            Txt_Pwd.Name = "Txt_Pwd";
            Txt_Pwd.Size = new Size(190, 27);
            Txt_Pwd.TabIndex = 3;
            Txt_Pwd.UseSystemPasswordChar = true;
            // 
            // Lable_Pwd2
            // 
            Lable_Pwd2.AutoSize = true;
            Lable_Pwd2.Location = new Point(24, 127);
            Lable_Pwd2.Name = "Lable_Pwd2";
            Lable_Pwd2.Size = new Size(88, 20);
            Lable_Pwd2.TabIndex = 4;
            Lable_Pwd2.Text = "确认密码：";
            // 
            // Txt_Pwd2
            // 
            Txt_Pwd2.Location = new Point(126, 123);
            Txt_Pwd2.Name = "Txt_Pwd2";
            Txt_Pwd2.Size = new Size(190, 27);
            Txt_Pwd2.TabIndex = 5;
            Txt_Pwd2.UseSystemPasswordChar = true;
            // 
            // Btn_Register
            // 
            Btn_Register.Location = new Point(126, 175);
            Btn_Register.Name = "Btn_Register";
            Btn_Register.Size = new Size(92, 28);
            Btn_Register.TabIndex = 6;
            Btn_Register.Text = "注册";
            Btn_Register.UseVisualStyleBackColor = true;
            Btn_Register.Click += Btn_Register_Click;
            // 
            // Btn_Cancel
            // 
            Btn_Cancel.Location = new Point(224, 175);
            Btn_Cancel.Name = "Btn_Cancel";
            Btn_Cancel.Size = new Size(92, 28);
            Btn_Cancel.TabIndex = 7;
            Btn_Cancel.Text = "取消";
            Btn_Cancel.UseVisualStyleBackColor = true;
            Btn_Cancel.Click += Btn_Cancel_Click;
            // 
            // Form_Register
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 238);
            Controls.Add(Btn_Cancel);
            Controls.Add(Btn_Register);
            Controls.Add(Txt_Pwd2);
            Controls.Add(Lable_Pwd2);
            Controls.Add(Txt_Pwd);
            Controls.Add(Lable_Pwd);
            Controls.Add(Txt_User);
            Controls.Add(Lable_User);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_Register";
            StartPosition = FormStartPosition.CenterParent;
            Text = "注册";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lable_User;
        private TextBox Txt_User;
        private Label Lable_Pwd;
        private TextBox Txt_Pwd;
        private Label Lable_Pwd2;
        private TextBox Txt_Pwd2;
        private Button Btn_Register;
        private Button Btn_Cancel;
    }
}
