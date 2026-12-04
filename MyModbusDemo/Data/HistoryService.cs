using Microsoft.EntityFrameworkCore;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo.Data
{
    // 历史采样表的读写：批量插入和按点位查时间范围
    public static class HistoryService
    {
        public static void Insert(List<HistoryData> samples)
        {
            using AppDbContext db = new AppDbContext();

            db.HistoryData.AddRange(samples);
            db.SaveChanges();
        }

        // 查这些点位在时间范围内的采样，按时间升序返回
        public static async Task<List<HistoryData>> QueryAsync(List<int> pointIds, DateTime start, DateTime end)
        {
            using AppDbContext db = new AppDbContext();

            // ToListAsync 等数据库时既不占 UI 线程也不占线程池线程
            return await db.HistoryData
                .AsNoTracking()
                .Where(h => pointIds.Contains(h.PointId) && h.CollectTime >= start && h.CollectTime <= end)
                .OrderBy(h => h.CollectTime)
                .ToListAsync();
        }
    }
}
   