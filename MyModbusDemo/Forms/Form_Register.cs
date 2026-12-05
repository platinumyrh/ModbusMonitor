using MyModbusDemo.Data;
using MyModbusDemo.Entities;

namespace MyModbusDemo
{
    public partial class Form_Register : Form
    {
        public Form_Register()
        {
            InitializeComponent();
        }

        private void Btn_Register_Click(object? sender, EventArgs e)
        {
            string username = Txt_User.Text.Trim();
            string password = Txt_Pwd.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            if (password != Txt_Pwd2.Text)
            {
                MessageBox.Show("两次输入的密码不一致");
                return;
            }

            try
            {
                if (!UserService.Register(username, password))
                {
                    MessageBox.Show("用户名已存在");
                    return;
                }

                LogManager.Write(LogType.Operation, "", "新用户注册：" + username);

                MessageBox.Show("注册成功，请登录");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Btn_Cancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
