using MyModbusDemo.Data;
using MyModbusDemo.Entities;

namespace MyModbusDemo
{
    public partial class UserManagePage : UserControl
    {
        public UserManagePage()
        {
            InitializeComponent();

            FillUsers();

            // 别的页面可能刚注册了新用户，每次打开这个页面重新列一遍
            VisibleChanged += (s, e) => { if (Visible) FillUsers(); };
        }

        private void FillUsers()
        {
            Dgv_Users.Rows.Clear();

            foreach (User user in UserService.GetAll())
            {
                Dgv_Users.Rows.Add(user.Id, user.Username, user.Role == UserRole.Admin ? "管理员" : "普通用户");
            }
        }

        // 把选中的普通用户提升为管理员
        private void Btn_SetAdmin_Click(object? sender, EventArgs e)
        {
            if (Dgv_Users.CurrentRow == null) return;

            int userId = (int)Dgv_Users.CurrentRow.Cells["Col_Id"].Value;
            string username = (string)Dgv_Users.CurrentRow.Cells["Col_Username"].Value;

            UserService.SetAdmin(userId);
            LogManager.Write(LogType.Operation, "", "用户 " + username + " 提升为管理员");

            FillUsers();
        }
    }
}
