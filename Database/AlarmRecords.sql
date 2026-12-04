-- 报警记录表：报警产生时插一条，解除或断开时补结束时间
-- 在 SSMS 里对着 ModbusDemo 库执行；重复执行不会丢已有数据
USE ModbusDemo;
GO

IF OBJECT_ID(N'dbo.AlarmRecords') IS NULL
BEGIN
    CREATE TABLE dbo.AlarmRecords (
        Id           BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PointId      INT           NOT NULL,    -- DevicePoints.Id
        DeviceName   NVARCHAR(50)  NOT NULL,
        PointName    NVARCHAR(50)  NOT NULL,
        Type         INT           NOT NULL,    -- 0 = 超上限，1 = 低于下限
        TriggerValue REAL          NOT NULL,
        LimitValue   REAL          NOT NULL,
        StartTime    DATETIME2(0)  NOT NULL,
        EndTime      DATETIME2(0)  NULL,        -- NULL = 还没解除
        IsActive     BIT           NOT NULL
    );

    -- 历史页按 开始时间 倒序查，这个索引就是给它的
    CREATE INDEX IX_AlarmRecords_StartTime ON dbo.AlarmRecords (StartTime DESC);
END
GO
