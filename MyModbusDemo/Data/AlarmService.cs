using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo.Data
{
    // 报警记录表的读写：产生时插入、结束时补结束时间、按条件查询
    public static class AlarmService
    {
        public static void Insert(AlarmRecord record)
        {
            using AppDbContext db = new AppDbContext();

            db.AlarmRecords.Add(record);
            db.SaveChanges();
        }

        // 报警解除：只改结束时间和状态，其余字段不动
        public static void Close(AlarmRecord record)
        {
            using AppDbContext db = new AppDbContext();

            db.AlarmRecords
                .Where(r => r.Id == record.Id)
                .ExecuteUpdate(s => s
                    .SetProperty(r => r.EndTime, record.EndTime)
                    .SetProperty(r => r.IsActive, false));
        }

        // 上次运行没等到解除的报警：进程重启后内存里已经没有它们了，这里统一补上结束时间
        public static int CloseOrphans()
        {
            using AppDbContext db = new AppDbContext();

            return db.AlarmRecords
                .Where(r => r.IsActive)
                .ExecuteUpdate(s => s
                    .SetProperty(r => r.EndTime, DateTime.Now)
                    .SetProperty(r => r.IsActive, false));
        }

        // 按开始时间查，type 传 null 表示查全部类型，deviceName 传 null 表示查全部设备
        public static async Task<List<AlarmRecord>> QueryAsync(AlarmType? type, DateTime start, DateTime end, string? deviceName = null, int maxCount = 1000)
        {
            using AppDbContext db = new AppDbContext();

            IQueryable<AlarmRecord> query = db.AlarmRecords
                .AsNoTracking()
                .Where(r => r.StartTime >= start && r.StartTime <= end);

            if (type != null)
            {
                query = query.Where(r => r.Type == type);
            }

            if (deviceName != null)
            {
                query = query.Where(r => r.DeviceName == deviceName);
            }

            return await query.OrderByDescending(r => r.StartTime).Take(maxCount).ToListAsync();
        }
    }
}
