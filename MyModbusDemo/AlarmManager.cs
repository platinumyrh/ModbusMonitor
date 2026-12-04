namespace MyModbusDemo
{
    // 报警判定：只在“正常↔报警”状态切换时产生记录，避免每个采集周期都记一条
    public static class AlarmManager
    {
        private static readonly object syncRoot = new object();
        private static readonly Dictionary<DevicePoint, AlarmRecord> activeMap = new Dictionary<DevicePoint, AlarmRecord>();

        // 当前活动报警，界面表格直接展示这份
        public static List<AlarmRecord> ActiveAlarms { get; } = new List<AlarmRecord>();

        // 已经恢复的历史记录，后面入库直接从这里取
        public static List<AlarmRecord> History { get; } = new List<AlarmRecord>();

        private static int version;

        // 采集线程改动列表时版本号 +1，界面据此决定要不要重画表格
        public static int Version
        {
            get
            {
                lock (syncRoot)
                {
                    return version;
                }
            }
        }

        public static List<AlarmRecord> GetActiveAlarms()
        {
            lock (syncRoot)
            {
                return new List<AlarmRecord>(ActiveAlarms);
            }
        }

        // 断开连接时调用：采集已停，活动报警等不到恢复，直接按结束处理
        public static void ClearActive()
        {
            lock (syncRoot)
            {
                if (ActiveAlarms.Count == 0) return;

                DateTime now = DateTime.Now;
                foreach (AlarmRecord record in ActiveAlarms)
                {
                    record.EndTime = now;
                    record.IsActive = false;
                    History.Add(record);
                }

                ActiveAlarms.Clear();
                activeMap.Clear();
                version++;
            }
        }

        // 一台设备采集完成后调用，逐点比较当前值和阈值
        public static void Check(Device device)
        {
            foreach (DevicePoint point in device.Points)
            {
                if (!device.LatestValues.TryGetValue(point, out float value)) continue;

                AlarmType? alarmType = GetAlarmType(point, value);

                lock (syncRoot)
                {
                    bool active = activeMap.TryGetValue(point, out AlarmRecord? old);

                    // 报警类型变了（含恢复正常），先把旧记录关掉
                    if (active && old!.Type != alarmType)
                    {
                        old.EndTime = DateTime.Now;
                        old.IsActive = false;
                        activeMap.Remove(point);
                        ActiveAlarms.Remove(old);
                        History.Add(old);
                        version++;
                        active = false;
                    }

                    // 从正常进入报警，才产生一条新记录
                    if (alarmType != null && !active)
                    {
                        AlarmRecord record = new AlarmRecord
                        {
                            DeviceName = device.Name,
                            PointName = point.Name,
                            Type = alarmType.Value,
                            TriggerValue = value,
                            LimitValue = alarmType == AlarmType.High ? point.HighLimit!.Value : point.LowLimit!.Value,
                            StartTime = DateTime.Now,
                            IsActive = true
                        };

                        activeMap[point] = record;
                        ActiveAlarms.Add(record);
                        version++;
                    }
                }
            }
        }

        private static AlarmType? GetAlarmType(DevicePoint point, float value)
        {
            if (point.HighLimit != null && value > point.HighLimit)
            {
                return AlarmType.High;
            }

            if (point.LowLimit != null && value < point.LowLimit)
            {
                return AlarmType.Low;
            }

            return null;
        }
    }
}
