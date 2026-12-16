#nullable disable
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;

namespace HalconCombineCsharp.Infra
{
    /// <summary>
    /// 分级日志：异步队列 + 单写线程，禁止检测线程同步写盘（否则拖慢节拍）。
    /// UI 通过 OnLog 事件增量追加，注意限行（建议 RichTextBox 最多 2000 行滚动）。
    /// </summary>
    public static class Logger
    {
        private static readonly BlockingCollection<string> Queue = new BlockingCollection<string>();

        /// <summary>日志事件（可能在后台线程触发，UI 订阅方需自行 Invoke 到主线程）。</summary>
        public static event Action<string> OnLog;

        static Logger()
        {
            var t = new Thread(Writer) { IsBackground = true, Name = "LogWriter" };
            t.Start();
        }

        public static void Info(string module, string msg) => Push("INFO", module, msg);
        public static void Warn(string module, string msg) => Push("WARN", module, msg);
        public static void Error(string module, string msg, Exception ex = null)
            => Push("ERROR", module, ex == null ? msg : $"{msg} | {ex.Message}");

        private static void Push(string level, string module, string msg)
        {
            var line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] [{module}] {msg}";
            try { Queue.Add(line); } catch { /* 队列关闭等极端情况忽略 */ }
            OnLog?.Invoke(line); // 同步抛给 UI（UI 内部负责跨线程）
        }

        private static void Writer()
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(dir);
            // 单写线程消费队列，落盘失败绝不能影响主流程
            foreach (var line in Queue.GetConsumingEnumerable())
            {
                try
                {
                    File.AppendAllText(Path.Combine(dir, $"{DateTime.Now:yyyyMMdd}.log"),
                                       line + Environment.NewLine);
                }
                catch { }
            }
        }
    }
}
