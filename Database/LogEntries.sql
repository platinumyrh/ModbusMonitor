-- 日志表：单独一个脚本，重复执行不会丢已有日志
-- 在 SSMS 里对着 ModbusDemo 库执行
USE ModbusDemo;
GO

IF OBJECT_ID(N'dbo.LogEntries') IS NULL
BEGIN
    CREATE TABLE dbo.LogEntries (
        Id          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LogTime     DATETIME2(0)   NOT NULL,
        LogType     INT            NOT NULL,    -- 0 = 报警，1 = 通讯，2 = 操作
        DeviceName  NVARCHAR(50)   NOT NULL,
        Content     NVARCHAR(500)  NOT NULL
    );

    CREATE INDEX IX_LogEntries_LogTime ON dbo.LogEntries (LogTime DESC);
END
GO
