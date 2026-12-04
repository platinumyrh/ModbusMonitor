-- 历史采样表：每 10 秒每个点位一行
-- 在 SSMS 里对着 ModbusDemo 库执行；重复执行不会丢已有数据
USE ModbusDemo;
GO

IF OBJECT_ID(N'dbo.HistoryData') IS NULL
BEGIN
    CREATE TABLE dbo.HistoryData (
        Id          BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PointId     INT           NOT NULL,    -- DevicePoints.Id
        Value       REAL          NOT NULL,
        CollectTime DATETIME2(0)  NOT NULL
    );

    -- 曲线页按 点位 + 时间范围 查，这个索引就是给它的
    CREATE INDEX IX_HistoryData_Point_Time ON dbo.HistoryData (PointId, CollectTime);
END
GO
