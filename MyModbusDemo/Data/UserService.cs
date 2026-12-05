using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;

namespace MyModbusDemo.Data
{
    // 用户表的读写：注册、登录、改权限
    public static class UserService
    {
        // 注册：用户名已被占用返回 false。新注册的一律是普通用户，管理员在用户管理页提升
        public static bool Register(string username, string password)
        {
            using AppDbContext db = new AppDbContext();

            if (db.Users.Any(u => u.Username == username)) return false;

            db.Users.Add(new User
            {
                Username = username,
                Password = password,
                Role = UserRole.User
            });

            db.SaveChanges();
            return true;
        }

        // 登录：用户名和密码都对上才返回这个用户，否则返回 null
        public static User? Login(string username, string password)
        {
            using AppDbContext db = new AppDbContext();

            return db.Users
                .AsNoTracking()
                .FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        // 用户管理页列出所有账号
        public static List<User> GetAll()
        {
            using AppDbContext db = new AppDbContext();

            return db.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToList();
        }

        // 用户管理页把普通用户提升为管理员
        public static void SetAdmin(int userId)
        {
            using AppDbContext db = new AppDbContext();

            db.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdate(s => s.SetProperty(u => u.Role, UserRole.Admin));
        }
    }
}
