using MyModbusDemo.Data;
using MyModbusDemo.Entities;

namespace MyModbusDemo
{
    public partial class Form_Login : Form
    {
        public Form_Login()
        {
            InitializeComponent();
        }

        private void Btn_Login_Click(object? sender, EventArgs e)
        {
            string username = Txt_User.Text.Trim();
            string password = Txt_Pwd.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("请输入用户名和密码");
                return;
            }

            try
            {
                User? user = UserService.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show("用户名或密码错误");
                    return;
                }

                UserSession.Username = user.Username;
                UserSession.Role = user.Role;

                LogManager.Write(LogType.Operation, "", "用户登录：" + user.Username);

                // 告诉 Program 登录通过了，可以进主窗体
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Btn_Register_Click(object? sender, EventArgs e)
        {
            Form_Register register = new Form_Register();
            register.ShowDialog();
        }
    }
}
