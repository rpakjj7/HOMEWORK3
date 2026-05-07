namespace HOMEWORK3.Interfaces
{
    public interface ILogger
    {
        void LogInfo(string serviceName, string message);
        void LogError(string serviceName, string message, Exception ex = null);
        void LogWarning(string serviceName, string message);
        void LogSuccess(string serviceName, string message);
    }
}