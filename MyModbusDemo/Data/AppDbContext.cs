using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Models;

namespace MyModbusDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ChannelConfig> Channels { get; set; } = null!;

        public DbSet<DeviceConfig> Devices { get; set; } = null!;

        public DbSet<DevicePointConfig> DevicePoints { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DbConfig.ConnectionString);
        }
    }
}
