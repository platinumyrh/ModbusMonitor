using Modbus;

namespace MyModbusDemo
{
    // 一个通道一个采集循环：同一连接不能并发发请求，多个从站靠切 SlaveId 串行读
    public static class DevicePoller
    {
        private static CancellationTokenSource? cts;
        private static Task? pollTask;

        public static DateTime LastCollectTime { get; private set; }

        public static bool IsRunning
        {
            get { return pollTask != null && !pollTask.IsCompleted; }
        }

        public static void Start(List<Device> devices)
        {
            if (IsRunning) return;

            cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;

            pollTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    foreach (Device device in devices)
                    {
                        if (token.IsCancellationRequested) break;

                        try
                        {
                            device.LastError = device.ReadAllPoints();

                            device.IsOnline = true;
                            device.LastCollectTime = DateTime.Now;
                            LastCollectTime = DateTime.Now;

                            // 值填好以后再做报警判定
                            AlarmManager.Check(device);
                        }
                        catch (SlaveException ex)
                        {
                            // 从站回了错误码，说明通信是通的，只是这次请求不合法
                            device.IsOnline = true;
                            device.LastError = "从站异常码 " + ex.SlaveExceptionCode + "（从站 " + ex.SlaveAddress + "）";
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
                        }
                    }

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
