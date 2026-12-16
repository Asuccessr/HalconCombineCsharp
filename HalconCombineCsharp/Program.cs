#nullable disable
using System;
using System.IO;
using System.Windows.Forms;

namespace HalconCombineCsharp
{
    internal static class Program
    {
        /// <summary>程序入口：带全局异常兜底，崩溃信息落到 startup_error.log 便于排查。</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.ThreadException += (s, e) => LogFatal(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => LogFatal(e.ExceptionObject as Exception);

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                LogFatal(ex);
                throw;
            }
        }

        private static void LogFatal(Exception ex)
        {
            if (ex == null) return;
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "startup_error.log");
                File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}\r\n\r\n");
            }
            catch { /* 日志失败不能再抛 */ }
        }
    }
}
