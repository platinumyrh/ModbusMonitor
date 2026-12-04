namespace MyModbusDemo.Data
{
    public static class DbConfig
    {
        // 按本机 SQL Server 实例名修改 Server；数据库和表由 Database/PumpStationDb.sql 创建
        public const string ConnectionString = "Server=localhost;Database=ModbusDemo;Trusted_Connection=True;Encrypt=False";
    }
}
