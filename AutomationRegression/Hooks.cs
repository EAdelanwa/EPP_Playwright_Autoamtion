using AutomationRegression.Drivers;
using AutomationRegression.Support;
using Microsoft.Playwright;
using Reqnroll;
using Reqnroll.BoDi;

namespace AutomationRegression.Support
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _container;
        private readonly FeatureContext _featureContext;
        private readonly ScenarioContext _scenarioContext;
        private Driver? _driver;

        public Hooks(IObjectContainer container, FeatureContext featureContext, ScenarioContext scenarioContext)
        {
            _container = container;
            _featureContext = featureContext;
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            ReportManager.InitializeReport();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            ReportManager.CreateTest(featureContext.FeatureInfo.Title, featureContext.FeatureInfo.Description);
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            // Initialize driver and DI
            _driver = new Driver();
            _container.RegisterInstanceAs<IPage>(_driver.Page);
            _container.RegisterInstanceAs<Driver>(_driver);

            // Create scenario in report
            ReportManager.CreateScenario(_scenarioContext.ScenarioInfo.Title);
            ReportManager.LogInfo($"Starting scenario: {_scenarioContext.ScenarioInfo.Title}");
        }

        [AfterStep]
        public async Task AfterStep()
        {
            string stepType = _scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            string stepText = _scenarioContext.StepContext.StepInfo.Text;
            string fullStepText = $"{stepType} {stepText}";

            if (_scenarioContext.TestError == null)
            {
                ReportManager.LogPass($"✅ {fullStepText}");
            }
            else
            {
                ReportManager.LogFail($"❌ {fullStepText}");
                ReportManager.LogFail($"Error: {_scenarioContext.TestError.Message}");

                // Capture screenshot on failure
                if (_driver != null)
                {
                    try
                    {
                        string screenshotPath = await CaptureScreenshot($"Failed_{stepType}_{DateTime.Now:HHmmss}");
                        ReportManager.AttachScreenshot(screenshotPath, "Failure Screenshot");
                    }
                    catch (Exception ex)
                    {
                        ReportManager.LogWarning($"Failed to capture screenshot: {ex.Message}");
                    }
                }
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            if (_scenarioContext.TestError == null)
            {
                ReportManager.LogPass($"Scenario completed successfully: {_scenarioContext.ScenarioInfo.Title}");
            }
            else
            {
                ReportManager.LogFail($"Scenario failed: {_scenarioContext.ScenarioInfo.Title}");
            }

            _driver?.Dispose();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ReportManager.FlushReport();

            // Open the report automatically (optional)
            string reportPath = Path.Combine(GetProjectRoot(), "TestResults", "ExtentReport.html");
            if (File.Exists(reportPath))
            {
                Console.WriteLine($"Test report generated: {reportPath}");
                // Uncomment the next line to auto-open the report
                // System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(reportPath) { UseShellExecute = true });
            }
        }

        private async Task<string> CaptureScreenshot(string screenshotName)
        {
            if (_driver?.Page == null) return string.Empty;

            string screenshotsFolder = Path.Combine(GetProjectRoot(), "TestResults", "Screenshots");
            Directory.CreateDirectory(screenshotsFolder);

            string screenshotPath = Path.Combine(screenshotsFolder, $"{screenshotName}.png");

            await _driver.Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true
            });

            return screenshotPath;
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