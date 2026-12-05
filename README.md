# Modbus 数据采集监控系统

基于 C# / .NET 8 / WinForms 的 Modbus 数据采集上位机：配置设备与点位、轮询采集、实时监控、历史曲线、报警与日志，数据全部落在 SQL Server。

## 功能

- **通信**：支持 Modbus TCP 和 Modbus RTU（串口），运行时在顶栏切换。
- **采集**：单线程轮询所有设备。地址相接的点位合并成一次块读；从站返回异常码时自动降级为逐点读；单次读超时 500ms，库内重发 1 次；每轮结束后固定间隔 1 秒。
- **断线重连**：连接掉线且用户没有主动断开时，每 5 秒按原参数重连一次，顶栏显示已重连次数；用户点"断开"后不再自动重连。
- **实时监控**：设备卡片显示各点位当前值，设备离线置灰，数值越过上下限变色；同页显示当前活动报警和点位实时曲线。
- **历史曲线**：按时间范围查询采样数据绘图，阶梯线、离线区间拆段、保持上次视图，可勾选显示已删除的点位。
- **报警**：按点位上下限判定，越限生成活动报警并写入报警记录，恢复后补结束时间；程序启动时把上次遗留的未结束报警统一收尾。报警记录页按时间、设备、类型查询并导出 CSV。
- **日志**：分报警、通讯、操作三类，按时间、设备、类型查询并导出 CSV；设备上下线和读取失败只在状态变化时记一条，不刷屏。
- **历史采样**：每 10 秒把各点位当前值存一行。
- **设备管理**（管理员）：设备和点位的增、删、改、启用停用。删除是软删除，历史采样和报警记录保留；改配置全程不停采集。
- **登录注册**：两级权限。管理员可进入设备管理和用户管理，普通用户点导航栏会收到无权限提示；管理员可在用户管理页把普通用户提升为管理员。
- **写库解耦**：报警、日志、历史采样都走后台队列异步写库，不占用采集线程。

## 技术栈

| 用途 | 技术 |
| --- | --- |
| 框架 | .NET 8（net8.0-windows） |
| 界面 | WinForms |
| Modbus 主站 | NModbus4.NetCore 3.0.0，串口用 System.IO.Ports |
| 数据访问 | EF Core 8.0.34 + SQL Server |
| 曲线绘图 | ScottPlot.WinForms 5.1.59 |

## 目录结构

```
MyModbusDemo/
  Program.cs          入口：先登录，通过后才进主窗体
  ModbusChannel.cs    一条连接（TCP 或串口）、串行锁、读写方法
  ModbusHelper.cs     单通道快捷方式、重连意图
  DevicePoller.cs     采集循环、断线重连、状态日志
  DeviceStore.cs      运行时设备表：线程安全快照 + 版本号
  AlarmManager.cs     报警判定与活动报警状态
  HistoryManager.cs   历史采样
  LogManager.cs       日志
  DbWriter.cs         后台写库队列
  UserSession.cs      当前登录用户
  Data/               EF Core 上下文、连接串、各表读写服务
  Entities/           数据库实体
  Models/             运行时模型（Device、DevicePoint）
  Forms/              登录、注册、连接参数、主窗体、设备与点位编辑
  Pages/              监控、曲线、报警记录、日志、设备管理、用户管理
Database/             建库建表 SQL
```

## 运行

### 环境

- Windows、.NET 8 SDK
- SQL Server。连接串在 `MyModbusDemo/Data/DbConfig.cs`，默认 `Server=localhost;Database=ModbusDemo;Trusted_Connection=True`
- Modbus 从站：真实设备或模拟器（例如 OpenModSim）

### 数据库

在 SSMS 里按顺序执行：

1. `Database/PumpStationDb.sql`：建库，建通道、设备、点位三张表并写入示例配置。注意它会先删这三张表再重建，不要在已有配置上重复执行。
2. `Database/AlarmRecords.sql`
3. `Database/HistoryData.sql`
4. `Database/LogEntries.sql`
5. 下面的补充脚本（设备管理和登录功能后加的表结构）：

```sql
USE ModbusDemo;
GO

-- 设备与点位的启用、软删除列
IF COL_LENGTH(N'dbo.Devices', N'Enabled') IS NULL
    ALTER TABLE dbo.Devices ADD Enabled BIT NOT NULL DEFAULT 1;
IF COL_LENGTH(N'dbo.Devices', N'IsDeleted') IS NULL
    ALTER TABLE dbo.Devices ADD IsDeleted BIT NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.DevicePoints', N'Enabled') IS NULL
    ALTER TABLE dbo.DevicePoints ADD Enabled BIT NOT NULL DEFAULT 1;
IF COL_LENGTH(N'dbo.DevicePoints', N'IsDeleted') IS NULL
    ALTER TABLE dbo.DevicePoints ADD IsDeleted BIT NOT NULL DEFAULT 0;
GO

-- 用户表：Role 0 = 普通用户，1 = 管理员
IF OBJECT_ID(N'dbo.Users') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL,
        Password NVARCHAR(50) NOT NULL,
        Role     INT          NOT NULL DEFAULT 0
    );
END
GO
```

再插入一个管理员账号，密码自己填：

```sql
INSERT INTO dbo.Users (Username, Password, Role) VALUES (N'admin', N'换成你的密码', 1);
```

### 启动

用 Visual Studio 打开 `MyModbusDemo.sln` 运行，或命令行：

```
dotnet run --project MyModbusDemo
```

登录后，在顶栏选择通信方式，点"创建主站"填连接参数，连接成功即自动开始采集。默认参数是 `127.0.0.1:502`（网口）和 `COM1 9600 8 1`（串口）。

设备清单在启动时从数据库读入，之后的增删改由设备管理页写库并同步内存，不需要重启。`Channels` 表里的通信参数目前只挂在设备对象上，真正建立连接用的是顶栏弹窗里输入的值。

## 已知限制

- 密码按明文存储，只适合演示；实际部署需要改成哈希。
- 只支持单条连接：所有设备共用一个通道，靠切换从站地址串行访问。
- 轮询节拍固定 1 秒，`Devices.PollInterval` 字段还没有接入采集循环。
- 目前只采集保持寄存器。线圈和离散输入的读写方法在通道层已经实现，还没有接入界面。
- 串口没有设置写超时。
- 监控页的实时曲线还没有做阶梯线和断点拆段，历史曲线页已支持。
