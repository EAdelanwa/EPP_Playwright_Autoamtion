using AutomationRegression.Support;

namespace AutomationRegression
{
    public static class LoggerHelper
    {
        public static void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            ReportManager.LogInfo(message);
        }

        public static void LogError(string message)
        {
            Console.WriteLine($"[ERROR] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            ReportManager.LogFail(message);
        }

        public static void LogWarning(string message)
        {
            Console.WriteLine($"[WARNING] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            ReportManager.LogWarning(message);
        }

        public static void LogPass(string message)
        {
            Console.WriteLine($"[PASS] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
            ReportManager.LogPass(message);
        }
    }
}