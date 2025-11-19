using System;

namespace QuickForge.Core.Interfaces
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception? ex = null);
    }
}
