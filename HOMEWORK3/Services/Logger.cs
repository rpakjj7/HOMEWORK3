using HOMEWORK3.Interfaces;

namespace HOMEWORK3.Services
{
    public class UiLogger : ILogger
    {

        private readonly string _logFilePath;
        private RichTextBox _richTextBoxLogs; 

        public UiLogger()
        {
            _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notifications.log");
            if (!File.Exists(_logFilePath))
                File.Create(_logFilePath).Close();
        }

        public void SetRichTextBoxOutput(RichTextBox richTextBox)
        {
            _richTextBoxLogs = richTextBox;
        }

        public void LogInfo(string serviceName, string message)
        {
            WriteLog("INFO", serviceName, message);
        }

        public void LogError(string serviceName, string message, Exception ex = null)
        {
            var fullMessage = message;
            if (ex != null)
                fullMessage += $" | Исключение: {ex.Message}\nStackTrace: {ex.StackTrace}";

            WriteLog("ERROR", serviceName, fullMessage);
        }

        public void LogWarning(string serviceName, string message)
        {
            WriteLog("WARNING", serviceName, message);
        }

        public void LogSuccess(string serviceName, string message)
        {
            WriteLog("SUCCESS", serviceName, message);
        }

        private void WriteLog(string level, string serviceName, string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logEntry = $"[{timestamp}] [{level,-7}] [{serviceName,-5}] {message}";

            try
            {
                File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            }
            catch { }

            Console.WriteLine(logEntry);

            if (_richTextBoxLogs != null)
            {
                if (_richTextBoxLogs.InvokeRequired)
                    _richTextBoxLogs.Invoke(new Action(() => AppendToRichTextBox(logEntry)));
                else
                    AppendToRichTextBox(logEntry);
            }
        }

        private void AppendToRichTextBox(string logEntry)
        {
            _richTextBoxLogs.AppendText(logEntry + "\n");
            _richTextBoxLogs.ScrollToCaret();
        }
    }
}