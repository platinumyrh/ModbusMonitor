using Modbus;
using MyModbusDemo.Entities;
using MyModbusDemo.Models;

namespace MyModbusDemo
{
    // 一个通道一个采集循环：同一连接不能并发发请求，多个从站靠切 SlaveId 串行读
    public static class DevicePoller
    {
        // 掉线后每隔这么久重连一次，一直试到连上
        private const int ReconnectIntervalSeconds = 5;

        private static CancellationTokenSource? cts;
        private static Task? pollTask;

        // 下一次重连的时间，只在采集线程里读写
        private static DateTime nextReconnectTime;

        public static DateTime LastCollectTime { get; private set; }

        public static bool IsRunning
        {
            get { return pollTask != null && !pollTask.IsCompleted; }
        }

        public static void Start()
        {
            if (IsRunning) return;

            cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            pollTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    // 用户没点断开、但连接已经掉了：按原参数重连，没连上之前下面的采集每台都会立刻抛异常
                    if (ModbusHelper.WantConnected && !ModbusHelper.IsConnected && DateTime.Now >= nextReconnectTime)
                    {
                        TryReconnect();
                    }

                    // 每轮取一份快照：设备管理页增删设备不用停采集
                    Device[] devices = DeviceStore.Snapshot();

                    foreach (Device device in devices)
                    {
                        if (token.IsCancellationRequested) break;

                        // 停用的设备不读：线拔了也不会超时、不报警、不写日志
                        if (!device.Enabled) continue;

                        // 上一轮的状态，用来判断这轮有没有翻转
                        bool wasOnline = device.IsOnline;
                        string lastError = device.LastError;

                        try
                        {
                            device.LastError = device.ReadAllPoints();

                            device.IsOnline = true;
                            device.LastCollectTime = DateTime.Now;
                            LastCollectTime = DateTime.Now;

                            LogStatusChange(device, wasOnline, lastError);

                            // 值填好以后再做报警判定
                            AlarmManager.Check(device);
                        }
                        catch (SlaveException ex)
                        {
                            // 从站回了错误码，说明通信是通的，只是这次请求不合法
                            device.IsOnline = true;
                            device.LastError = "从站异常码 " + ex.SlaveExceptionCode + "（从站 " + ex.SlaveAddress + "）";

                            LogStatusChange(device, wasOnline, lastError);
                        }
                        catch (ObjectDisposedException)
                        {
                            // 正在断开连接，通道已经释放，不算设备故障
                        }
                        catch (Exception ex)
                        {
                            // 超时、断连、库内部错误等：标记离线，本轮继续采集其他设备
                            device.IsOnline = false;
                            device.LastError = ex.GetType().Name + "：" + ex.Message;

                            LogStatusChange(device, wasOnline, lastError);
                        }

                        // 首轮采集跑完就不算新增了：新增的设备在这一轮之前显示"连接中"
                        device.IsNew = false;
                    }

                    // 一轮结束：满 10 秒就存一次历史采样
                    HistoryManager.Sample(devices);

                    try
                    {
                        await Task.Delay(1000, token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            });
        }

        // 重连一次：成功就清零计数，失败就排下一次；日志只在开始、成功、每 10 次失败时写，避免刷屏
        private static void TryReconnect()
        {
            ModbusHelper.ReconnectAttempts++;
            int attempt = ModbusHelper.ReconnectAttempts;

            if (attempt == 1)
            {
                LogManager.Write(LogType.Comm, "", "连接已断开，开始自动重连");
            }

            if (ModbusHelper.TryReconnect())
            {
                LogManager.Write(LogType.Comm, "", "第 " + attempt + " 次重连成功");
                ModbusHelper.ReconnectAttempts = 0;
                nextReconnectTime = default;
                return;
            }

            nextReconnectTime = DateTime.Now.AddSeconds(ReconnectIntervalSeconds);

            if (attempt % 10 == 0)
            {
                LogManager.Write(LogType.Comm, "", "已重连 " + attempt + " 次仍失败：" + ModbusHelper.LastReconnectError);
            }
        }

        // 只在状态翻转或失败原因变化时记一条，否则离线设备每秒都会写一条日志
        private static void LogStatusChange(Device device, bool wasOnline, string lastError)        {
            if (device.IsOnline != wasOnline)
            {
                LogManager.Write(LogType.Comm, device.Name,
                    device.IsOnline ? "设备上线" : "设备离线：" + device.LastError);
            }

            // 离线时失败原因已经写进上一条了，这里只记在线状态下的部分失败
            if (device.IsOnline && device.LastError != lastError)
            {
                LogManager.Write(LogType.Comm, device.Name,
                    device.LastError == "" ? "读取恢复正常" : "读取失败：" + device.LastError);
            }
        }

        public static void Stop()
        {
            if (cts == null) return;

            cts.Cancel();

            // 等采集线程真正退出再返回：读操作有超时兜底，最多等一轮读取
            // 如果提前放手，Disconnect 释放 master 时会和还在库内部读的线程撞上
            try
            {
                pollTask?.Wait(3000);
            }
            catch
            {
            }

            cts.Dispose();
            cts = null;
            pollTask = null;
        }
    }
}
