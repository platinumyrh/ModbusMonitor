-- 泵站监控数据库：建库 + 建表 + 默认三台设备的种子数据
-- 在 SSMS 里整段执行即可；重复执行会先删表再重建（开发库用）
IF DB_ID(N'ModbusDemo') IS NULL
    CREATE DATABASE ModbusDemo;
GO
USE ModbusDemo;
GO

IF OBJECT_ID(N'dbo.DevicePoints') IS NOT NULL DROP TABLE dbo.DevicePoints;
IF OBJECT_ID(N'dbo.Devices') IS NOT NULL DROP TABLE dbo.Devices;
IF OBJECT_ID(N'dbo.Channels') IS NOT NULL DROP TABLE dbo.Channels;
GO

-- 连接（一个 IP:端口 或 一个串口）
CREATE TABLE dbo.Channels (
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name            NVARCHAR(50)  NOT NULL,
    Mode            INT           NOT NULL,    -- 0 = 网口(TCP)，1 = 串口
    IpAddress       NVARCHAR(50)  NOT NULL,
    Port            INT           NOT NULL,
    SerialPortName  NVARCHAR(20)  NOT NULL,
    BaudRate        INT           NOT NULL,
    DataBits        INT           NOT NULL,
    StopBits        INT           NOT NULL     -- System.IO.Ports.StopBits 的值，One = 1
);

-- 设备（一个从站）
CREATE TABLE dbo.Devices (
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ChannelId       INT           NOT NULL,
    Name            NVARCHAR(50)  NOT NULL,
    SlaveId         TINYINT       NOT NULL,
    PollInterval    INT           NOT NULL,    -- 轮询周期，毫秒
    CONSTRAINT FK_Devices_Channels FOREIGN KEY (ChannelId) REFERENCES dbo.Channels (Id) ON DELETE CASCADE
);

-- 点位
CREATE TABLE dbo.DevicePoints (
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DeviceId        INT           NOT NULL,
    Name            NVARCHAR(50)  NOT NULL,
    Address         INT           NOT NULL,    -- Modbus 寄存器地址 0~65535
    Type            INT           NOT NULL,    -- 0 = Int，1 = Float
    HighWordFirst   BIT           NOT NULL,   -- 浮点字序：1 = 高字在前(ABCD)，0 = 低字在前(CDAB)
    Unit            NVARCHAR(20)  NOT NULL,
    HighLimit       REAL          NULL,       -- 报警上限，NULL = 不判
    LowLimit        REAL          NULL,       -- 报警下限，NULL = 不判
    CONSTRAINT FK_DevicePoints_Devices FOREIGN KEY (DeviceId) REFERENCES dbo.Devices (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_Devices_ChannelId ON dbo.Devices (ChannelId);
CREATE INDEX IX_DevicePoints_DeviceId ON dbo.DevicePoints (DeviceId);
GO

-- 默认配置：和原来写死的三台设备一致
SET IDENTITY_INSERT dbo.Channels ON;
INSERT INTO dbo.Channels (Id, Name, Mode, IpAddress, Port, SerialPortName, BaudRate, DataBits, StopBits)
VALUES (1, N'本机 OpenModSim', 0, '127.0.0.1', 502, 'COM1', 9600, 8, 1);
SET IDENTITY_INSERT dbo.Channels OFF;

SET IDENTITY_INSERT dbo.Devices ON;
INSERT INTO dbo.Devices (Id, ChannelId, Name, SlaveId, PollInterval)
VALUES
    (1, 1, N'1#水泵',     1, 1000),
    (2, 1, N'2#水泵',     2, 1000),
    (3, 1, N'水池液位计', 3, 1000);
SET IDENTITY_INSERT dbo.Devices OFF;

SET IDENTITY_INSERT dbo.DevicePoints ON;
INSERT INTO dbo.DevicePoints (Id, DeviceId, Name, Address, Type, HighWordFirst, Unit, HighLimit, LowLimit)
VALUES
    -- 1#水泵
    (1,  1, N'出口压力',   0, 1, 1, N'MPa',   0.6,  0.2),
    (2,  1, N'瞬时流量',   2, 1, 1, N'm³/h',  NULL, 5),
    (3,  1, N'电机温度',   4, 1, 1, N'℃',    75,   NULL),
    (4,  1, N'转速',       6, 0, 1, N'rpm',   NULL, NULL),
    -- 2#水泵
    (5,  2, N'出口压力',   0, 1, 1, N'MPa',   0.6,  0.2),
    (6,  2, N'瞬时流量',   2, 1, 1, N'm³/h',  NULL, 5),
    (7,  2, N'电机温度',   4, 1, 1, N'℃',    75,   NULL),
    (8,  2, N'转速',       6, 0, 1, N'rpm',   NULL, NULL),
    -- 水池液位计
    (9,  3, N'液位',       0, 1, 1, N'm',     4.5,  1),
    (10, 3, N'水温',       2, 1, 1, N'℃',    NULL, NULL);
SET IDENTITY_INSERT dbo.DevicePoints OFF;
GO
