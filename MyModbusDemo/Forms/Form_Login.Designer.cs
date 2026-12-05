namespace MyModbusDemo
{
    partial class Form_Login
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
            Btn_Login = new Button();
            Btn_Register = new Button();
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
            Txt_User.Location = new Point(110, 27);
            Txt_User.Name = "Txt_User";
            Txt_User.Size = new Size(200, 27);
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
            Txt_Pwd.Location = new Point(110, 75);
            Txt_Pwd.Name = "Txt_Pwd";
            Txt_Pwd.Size = new Size(200, 27);
            Txt_Pwd.TabIndex = 3;
            Txt_Pwd.UseSystemPasswordChar = true;
            // 
            // Btn_Login
            // 
            Btn_Login.Location = new Point(110, 127);
            Btn_Login.Name = "Btn_Login";
            Btn_Login.Size = new Size(92, 28);
            Btn_Login.TabIndex = 4;
            Btn_Login.Text = "登录";
            Btn_Login.UseVisualStyleBackColor = true;
            Btn_Login.Click += Btn_Login_Click;
            // 
            // Btn_Register
            // 
            Btn_Register.Location = new Point(218, 127);
            Btn_Register.Name = "Btn_Register";
            Btn_Register.Size = new Size(92, 28);
            Btn_Register.TabIndex = 5;
            Btn_Register.Text = "注册";
            Btn_Register.UseVisualStyleBackColor = true;
            Btn_Register.Click += Btn_Register_Click;
            // 
            // Form_Login
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 190);
            Controls.Add(Btn_Register);
            Controls.Add(Btn_Login);
            Controls.Add(Txt_Pwd);
            Controls.Add(Lable_Pwd);
            Controls.Add(Txt_User);
            Controls.Add(Lable_User);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "登录";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lable_User;
        private TextBox Txt_User;
        private Label Lable_Pwd;
        private TextBox Txt_Pwd;
        private Button Btn_Login;
        private Button Btn_Register;
    }
}
