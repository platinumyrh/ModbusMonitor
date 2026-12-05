using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo.Data
{
    // 日志表的读写：批量插入和按条件查询
    public static class LogService
    {
        public static void Insert(List<LogEntry> entries)
        {
            using AppDbContext db = new AppDbContext();

            db.LogEntries.AddRange(entries);
            db.SaveChanges();
        }

        // type 传 null 表示查全部类型，deviceName 传 null 表示查全部设备
        public static async Task<List<LogEntry>> QueryAsync(LogType? type, DateTime start, DateTime end, string? deviceName = null, int maxCount = 1000)
        {
            using AppDbContext db = new AppDbContext();

            IQueryable<LogEntry> query = db.LogEntries
                .AsNoTracking()
                .Where(e => e.LogTime >= start && e.LogTime <= end);

            if (type != null)
            {
                query = query.Where(e => e.LogType == type);
            }

            if (deviceName != null)
            {
                query = query.Where(e => e.DeviceName == deviceName);
            }

            // ToListAsync 等数据库时既不占 UI 线程也不占线程池线程
            return await query.OrderByDescending(e => e.LogTime).Take(maxCount).ToListAsync();
        }
    }
}
