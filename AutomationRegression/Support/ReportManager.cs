using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace AutomationRegression.Support
{
    public class ReportManager
    {
        private static ExtentReports _extent;
        private static ExtentTest _test;
        private static ExtentTest _scenario;

        public static void InitializeReport()
        {
            if (_extent == null)
            {
                string reportPath = Path.Combine(GetProjectRoot(), "TestResults", "ExtentReport.html");
                Directory.CreateDirectory(Path.GetDirectoryName(reportPath));

                var htmlReporter = new ExtentSparkReporter(reportPath);
                htmlReporter.Config.DocumentTitle = "Automation Test Report";
                htmlReporter.Config.ReportName = "EPP Application Test Results";
                htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

                _extent = new ExtentReports();
                _extent.AttachReporter(htmlReporter);
                _extent.AddSystemInfo("Environment", "Test");
                _extent.AddSystemInfo("Browser", "Chrome");
                _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            }
        }

        public static void CreateTest(string testName, string description = "")
        {
            _test = _extent.CreateTest(testName, description);
        }

        public static void CreateScenario(string scenarioName)
        {
            _scenario = _test.CreateNode(scenarioName);
        }

        public static void LogPass(string message)
        {
            _scenario?.Pass(message);
        }

        public static void LogFail(string message)
        {
            _scenario?.Fail(message);
        }

        public static void LogInfo(string message)
        {
            _scenario?.Info(message);
        }

        public static void LogWarning(string message)
        {
            _scenario?.Warning(message);
        }

        public static void AttachScreenshot(string screenshotPath, string description = "Screenshot")
        {
            if (File.Exists(screenshotPath))
            {
                _scenario?.AddScreenCaptureFromPath(screenshotPath, description);
            }
        }

        public static void FlushReport()
        {
            _extent?.Flush();
        }

        private static string GetProjectRoot()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            DirectoryInfo directory = new DirectoryInfo(currentDirectory);

            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? currentDirectory;
        }
    }
}