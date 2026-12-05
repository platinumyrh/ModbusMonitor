using MyModbusDemo.Entities;

namespace MyModbusDemo
{
    // 当前登录的用户：登录窗体写，主窗体读
    public static class UserSession
    {
        public static string Username { get; set; } = "";

        public static UserRole Role { get; set; } = UserRole.User;

        public static bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }
    }
}
