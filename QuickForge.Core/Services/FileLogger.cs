using System;
using System.IO;
using QuickForge.Core.Interfaces;

namespace QuickForge.Core.Services
{
    public class FileLogger : ILogger
    {
        private readonly string _logPath;
        private readonly object _lock = new object();

        public FileLogger()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string logDir = Path.Combine(appData, "QuickForgeActions", "logs");
            Directory.CreateDirectory(logDir);
            _logPath = Path.Combine(logDir, "quickforge.log");
        }

        public void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public void LogError(string message, Exception? ex = null)
        {
            string fullMessage = message;
            if (ex != null)
            {
                fullMessage += $"\nException: {ex}";
            }
            Log("ERROR", fullMessage);
        }

        private void Log(string level, string message)
        {
            try
            {
                lock (_lock)
                {
                    string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}";
                    File.AppendAllText(_logPath, logEntry);
                }
            }
            catch
            {
                // Fail silently as per requirements (no popups)
            }
        }
    }
}
