using System;
using System.IO;
using System.Text;

namespace PhongKhamYTe.Helpers
{
    /// <summary>
    /// Helper class for logging debug information to file
    /// </summary>
    public static class DebugLogger
    {
        private static readonly string LogDirectory = @"D:\Đồ án 1\Đồ án\docs\testing";
        private static readonly object lockObj = new object();

        /// <summary>
        /// Log a message to debug file with timestamp
        /// </summary>
        public static void Log(string message, string category = "DEBUG")
        {
            try
            {
                // Ensure directory exists
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string logFileName = $"debug_log_{DateTime.Now:yyyyMMdd}.txt";
                string logFilePath = Path.Combine(LogDirectory, logFileName);

                string logEntry = $"[{timestamp}] [{category}] {message}";

                // Thread-safe file writing
                lock (lockObj)
                {
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (Exception ex)
            {
                // Silently fail - don't break application if logging fails
                System.Diagnostics.Debug.WriteLine($"DebugLogger failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Log an exception with full details
        /// </summary>
        public static void LogException(Exception ex, string context = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"EXCEPTION in {context}");
            sb.AppendLine($"Message: {ex.Message}");
            sb.AppendLine($"Type: {ex.GetType().FullName}");
            sb.AppendLine($"Stack Trace:");
            sb.AppendLine(ex.StackTrace);
            
            if (ex.InnerException != null)
            {
                sb.AppendLine($"Inner Exception: {ex.InnerException.Message}");
            }

            Log(sb.ToString(), "ERROR");
        }

        /// <summary>
        /// Start a new log session with separator
        /// </summary>
        public static void StartSession(string sessionName)
        {
            Log("", "SESSION");
            Log("=".PadRight(80, '='), "SESSION");
            Log($"SESSION START: {sessionName}", "SESSION");
            Log("=".PadRight(80, '='), "SESSION");
        }

        /// <summary>
        /// Clear today's log file
        /// </summary>
        public static void ClearTodayLog()
        {
            try
            {
                string logFileName = $"debug_log_{DateTime.Now:yyyyMMdd}.txt";
                string logFilePath = Path.Combine(LogDirectory, logFileName);

                if (File.Exists(logFilePath))
                {
                    File.Delete(logFilePath);
                }
            }
            catch
            {
                // Silently fail
            }
        }
    }
}
