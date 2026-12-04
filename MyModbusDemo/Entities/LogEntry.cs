using System.ComponentModel.DataAnnotations;

namespace MyModbusDemo.Entities
{
    // 0/1/2 和日志页类型下拉的顺序一致：报警、通讯、操作
    public enum LogType
    {
        Alarm = 0,
        Comm = 1,
        Operation = 2
    }

    // 一条日志：时间 + 类型 + 设备 + 一句话内容
    public class LogEntry
    {
        public int Id { get; set; }

        public DateTime LogTime { get; set; }

        public LogType LogType { get; set; }

        [MaxLength(50)]
        public string DeviceName { get; set; } = "";

        [MaxLength(500)]
        public string Content { get; set; } = "";
    }
}
