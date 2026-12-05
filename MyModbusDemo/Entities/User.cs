using System.ComponentModel.DataAnnotations;

namespace MyModbusDemo.Entities
{
    // 0 普通用户，1 管理员，和 Users 表的 Role 列一致
    public enum UserRole
    {
        User = 0,
        Admin = 1
    }

    // 一个登录账号，密码按明文存
    public class User
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Username { get; set; } = "";

        [MaxLength(50)]
        public string Password { get; set; } = "";

        public UserRole Role { get; set; }
    }
}
