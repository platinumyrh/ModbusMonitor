using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ChannelConfig> Channels { get; set; } = null!;

        public DbSet<DeviceConfig> Devices { get; set; } = null!;

        public DbSet<DevicePointConfig> DevicePoints { get; set; } = null!;

        public DbSet<LogEntry> LogEntries { get; set; } = null!;

        public DbSet<HistoryData> HistoryData { get; set; } = null!;

        public DbSet<AlarmRecord> AlarmRecords { get; set; } = null!;

        public DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DbConfig.ConnectionString);
        }
    }
}
