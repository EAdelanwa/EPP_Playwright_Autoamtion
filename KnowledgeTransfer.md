[[_TOC_]]

---

# Playwright BDD Automation Framework — Knowledge Transfer

This document is a complete guide for setting up and extending the Playwright BDD test automation framework from scratch. It covers environment setup, project creation, framework architecture, coding conventions, and running tests.

---

## 1. Overview

### What the framework does
This is a .NET 8.0 test automation framework that drives a web browser to perform end-to-end regression testing against a Microsoft Dynamics 365 application.

### Technology stack

| Technology | Role |
|---|---|
| **C# / .NET 8.0** | Language and runtime |
| **Microsoft Playwright** | Browser automation engine (controls Chromium) |
| **Reqnroll** | BDD framework — reads Gherkin `.feature` files and maps steps to C# methods |
| **NUnit** | Test runner — discovers and executes tests |
| **ExtentReports** | Generates an HTML test report after each run |
| **NLog** | Writes timestamped log messages to the console and a rolling log file |
| **Newtonsoft.Json** | Deserialises the `credentials.json` file at runtime |

### How the layers connect

```
Feature file (.feature)
    └── Step Definitions (.cs)          ← thin orchestration only
            └── Page Object Model (.cs) ← all browser interaction lives here
                    └── BasePageObjects ← shared Playwright helpers
                            └── IPage   ← Playwright browser page (injected by Hooks)
```

---

## 2. Prerequisites

Install the following tools before creating the project. All items are free unless noted.

### 2.1 Visual Studio 2022

Download from: https://visualstudio.microsoft.com/vs/

During installation, select the workload:
- **ASP.NET and web development** — includes .NET 8 SDK

Minimum edition: **Community** (free).

### 2.2 .NET 8 SDK

Visual Studio installs this automatically with the workload above.

To verify, open a terminal and run:

```
dotnet --version
```

Expected output: `8.0.x`

### 2.3 Reqnroll Visual Studio Extension

This adds Gherkin syntax highlighting and step navigation inside Visual Studio.

1. Open Visual Studio
2. Go to **Extensions → Manage Extensions**
3. Search for **Reqnroll for Visual Studio 2022**
4. Click **Download** and restart Visual Studio

### 2.4 Git

Download from: https://git-scm.com/

Used for cloning and version-controlling the project.

### 2.5 PowerShell 7+

Required to install Playwright's browser binaries after the first build.

Download from: https://github.com/PowerShell/PowerShell/releases

Verify with:

```
pwsh --version
```

---

## 3. Creating the Project from Scratch

### 3.1 Create the solution and project

1. Open Visual Studio 2022
2. Click **Create a new project**
3. Search for **Class Library**
4. Select **Class Library** targeting **.NET** (not .NET Framework)
5. Click **Next**
6. Set:
   - **Solution name:** `AutomationRegression`
   - **Project name:** `AutomationRegression`
   - Choose your local folder
7. Set **Framework** to **.NET 8.0**
8. Click **Create**

Visual Studio creates a solution file (`.sln`) and a project file (`.csproj`) inside a subfolder of the same name.

Delete the default `Class1.cs` file that Visual Studio generates.

### 3.2 Replace the .csproj content

Open `AutomationRegression.csproj` and replace all content with the following:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <WarningsAsErrors />
    <WarningsNotAsErrors>CS8600;CS8601;CS8602;CS8603;CS8604</WarningsNotAsErrors>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="ExtentReports" Version="5.0.4" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.10.0" />
    <PackageReference Include="Microsoft.Playwright.NUnit" Version="1.55.0" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <PackageReference Include="NLog" Version="6.0.3" />
    <PackageReference Include="Reqnroll.NUnit" Version="2.2.1" />
    <PackageReference Include="nunit" Version="3.14.0" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
  </ItemGroup>

</Project>
```

### 3.3 Restore NuGet packages

Right-click the solution in **Solution Explorer → Restore NuGet Packages**, or run:

```
dotnet restore
```

### 3.4 Create the folder structure

Inside the `AutomationRegression` project folder, create the following subfolders manually (right-click project → **Add → New Folder**):

```
AutomationRegression/
├── Drivers/
├── Features/
├── POM/
├── StepDefinitions/
└── Support/
```

### 3.5 Install Playwright browser binaries

Playwright needs to download the Chromium browser the first time. After building the project once (**Build → Build Solution**), open a terminal in the project folder and run:

```
pwsh bin/Debug/net8.0/playwright.ps1 install
```

This downloads Chromium (and other browsers) into Playwright's cache. It only needs to be run once per machine.

> **Note:** If the build output folder path is different (e.g. `bin/Release/net8.0/`), adjust the path accordingly.

---

## 4. Configuration Files

Create each of the following files exactly as shown.

### 4.1 NLog.config

Location: `AutomationRegression/NLog.config`

In Solution Explorer, right-click the project → **Add → New Item → XML File**, name it `NLog.config`.

Then right-click the file → **Properties** → set **Copy to Output Directory** to `Copy if newer`.

Content:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd"
      xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"
      autoReload="true"
      throwConfigExceptions="true">

  <targets>
    <target name="console" xsi:type="Console"
            layout="${longdate}|${level:uppercase=true}|${message}" />

    <target name="file" xsi:type="File"
            fileName="${basedir}/logs/${shortdate}.log"
            layout="${longdate}|${level:uppercase=true}|${message}"
            archiveFileName="${basedir}/logs/archive/{#}.log"
            archiveEvery="Day"
            archiveNumbering="Rolling"
            maxArchiveFiles="7" />
  </targets>

  <rules>
    <logger name="*" minlevel="Debug" writeTo="console" />
    <logger name="*" minlevel="Debug" writeTo="file" />
  </rules>

</nlog>
```

### 4.2 test.runsettings

Location: `AutomationRegression/test.runsettings`

Create this the same way as the NLog file (XML File, rename to `test.runsettings`). Set **Copy to Output Directory** to `Copy if newer`.

Content:

```xml
<?xml version="1.0" encoding="utf-8"?>
<RunSettings>
  <RunConfiguration>
    <ResultsDirectory>$(SolutionDir)\TestResults</ResultsDirectory>
    <!-- 20-minute timeout per test session (Dynamics pages can be slow) -->
    <TestSessionTimeout>1200000</TestSessionTimeout>
  </RunConfiguration>
  <LoggerRunSettings>
    <Loggers>
      <Logger friendlyName="trx" />
    </Loggers>
  </LoggerRunSettings>
</RunSettings>
```

To activate this file in Visual Studio: **Test → Configure Run Settings → Select Solution-Wide runsettings File** → browse to `test.runsettings`.

### 4.3 credentials.json

Location: `AutomationRegression/POM/credentials.json`

Create this file inside the `POM` folder. Set **Copy to Output Directory** to `Copy if newer`.

Content:

```json
{
  "email": "<your-test-account-email>",
  "password": ""
}
```

> **Important:** Never commit this file with the `password` field populated. Fill the password locally before running tests. Add `credentials.json` to your `.gitignore` or ensure your team policy prevents committing secrets.

---

## 5. Core Infrastructure Files

Create these files in the order listed. Each one depends on the one before it.

### 5.1 LoggerHelper.cs

Location: `AutomationRegression/LoggerHelper.cs`

A static facade that standardises log output. All POM classes and step definitions call this — never call `Console.WriteLine` or `ReportManager` directly from those layers.

```csharp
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
```

### 5.2 Support/ReportManager.cs

Location: `AutomationRegression/Support/ReportManager.cs`

Manages the ExtentReports HTML report. It is only ever called from `Hooks.cs` and `LoggerHelper.cs`. Never call it directly from POM or step definition classes.

```csharp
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
                htmlReporter.Config.ReportName = "Application Test Results";
                htmlReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

                _extent = new ExtentReports();
                _extent.AttachReporter(htmlReporter);
                _extent.AddSystemInfo("Environment", "Test");
                _extent.AddSystemInfo("Browser", "Chrome");
                _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            }
        }

        public static void CreateTest(string testName, string description = "")
            => _test = _extent.CreateTest(testName, description);

        public static void CreateScenario(string scenarioName)
            => _scenario = _test.CreateNode(scenarioName);

        public static void LogPass(string message)    => _scenario?.Pass(message);
        public static void LogFail(string message)    => _scenario?.Fail(message);
        public static void LogInfo(string message)    => _scenario?.Info(message);
        public static void LogWarning(string message) => _scenario?.Warning(message);

        public static void AttachScreenshot(string screenshotPath, string description = "Screenshot")
        {
            if (File.Exists(screenshotPath))
                _scenario?.AddScreenCaptureFromPath(screenshotPath, description);
        }

        public static void FlushReport() => _extent?.Flush();

        private static string GetProjectRoot()
        {
            var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (directory != null && !directory.GetFiles("*.csproj").Any())
                directory = directory.Parent;
            return directory?.FullName ?? Directory.GetCurrentDirectory();
        }
    }
}
```

### 5.3 Drivers/Driver.cs

Location: `AutomationRegression/Drivers/Driver.cs`

Launches Chromium and exposes a single `IPage` instance per scenario. Implements `IDisposable` so Reqnroll can clean up the browser after each scenario.

```csharp
using Microsoft.Playwright;
using Reqnroll;

namespace AutomationRegression.Drivers
{
    [Binding]
    public class Driver : IDisposable
    {
        private readonly Task<IPage> _page;
        private IBrowser? _browser;
        private bool _disposed = false;

        public Driver() => _page = Task.Run(InitializePlaywright);

        public IPage Page => _page.Result;

        public void Dispose()
        {
            if (!_disposed)
            {
                _browser?.CloseAsync().GetAwaiter().GetResult();
                _disposed = true;
            }
        }

        private async Task<IPage> InitializePlaywright()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false   // run with a visible browser window
            });
            return await _browser.NewPageAsync();
        }
    }
}
```

### 5.4 Hooks.cs

Location: `AutomationRegression/Hooks.cs`

The lifecycle controller for the entire framework. It wires dependency injection, manages the report hierarchy, and captures screenshots on step failure.

```csharp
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
            _driver = new Driver();
            _container.RegisterInstanceAs<IPage>(_driver.Page);
            _container.RegisterInstanceAs<Driver>(_driver);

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
                ReportManager.LogPass($"Scenario completed successfully: {_scenarioContext.ScenarioInfo.Title}");
            else
                ReportManager.LogFail($"Scenario failed: {_scenarioContext.ScenarioInfo.Title}");

            _driver?.Dispose();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            ReportManager.FlushReport();

            string reportPath = Path.Combine(GetProjectRoot(), "TestResults", "ExtentReport.html");
            if (File.Exists(reportPath))
                Console.WriteLine($"Test report generated: {reportPath}");
        }

        private async Task<string> CaptureScreenshot(string screenshotName)
        {
            if (_driver?.Page == null) return string.Empty;

            string folder = Path.Combine(GetProjectRoot(), "TestResults", "Screenshots");
            Directory.CreateDirectory(folder);

            string path = Path.Combine(folder, $"{screenshotName}.png");
            await _driver.Page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
            return path;
        }

        private static string GetProjectRoot()
        {
            var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (directory != null && !directory.GetFiles("*.csproj").Any())
                directory = directory.Parent;
            return directory?.FullName ?? Directory.GetCurrentDirectory();
        }
    }
}
```

### 5.5 Credentials.cs

Location: `AutomationRegression/Credentials.cs`

Deserialises `credentials.json` at runtime. Only `LoginStepDefinitions` should call this class.

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutomationRegression
{
    public class Credentials
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        public static Credentials LoadFromProject(string relativePath = "POM\\credentials.json")
        {
            string projectRoot = GetProjectRootDirectory();
            string fullPath = Path.Combine(projectRoot, relativePath);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Credentials file not found at: {fullPath}");

            string json = File.ReadAllText(fullPath);
            var credentials = JsonSerializer.Deserialize<Credentials>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return credentials ?? throw new InvalidOperationException("Failed to deserialise credentials file");
        }

        private static string GetProjectRootDirectory()
        {
            var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (directory != null && !directory.GetFiles("*.csproj").Any())
                directory = directory.Parent;

            return directory?.FullName
                ?? throw new DirectoryNotFoundException("Could not find project root directory");
        }
    }
}
```

### 5.6 POM/BasePageObjects.cs

Location: `AutomationRegression/POM/BasePageObjects.cs`

The base class that every Page Object Model class must inherit from. It holds shared Playwright wrappers, shared ribbon locators (New, Save, Save & Close), timing constants, and reusable helper methods.

> **Rule:** Never define locators or Playwright calls inside step definitions. All browser interaction belongs in a POM class. All POM classes must inherit `BasePageObjects`.

```csharp
using Microsoft.Playwright;

namespace AutomationRegression.POM
{
    public class BasePageObjects
    {
        private readonly IPage _page;

        // ── Timing constants ──────────────────────────────────────────────────
        private const int SaveDelayMs           = 1000;
        private const int DropdownDelayMs       = 500;
        private const int SaveCompletionDelayMs = 2000;

        // ── Shared ribbon locators ────────────────────────────────────────────
        protected readonly ILocator NewButton;
        protected readonly ILocator SaveButton;
        protected readonly ILocator SaveAndCloseButton;

        public BasePageObjects(IPage page)
        {
            _page = page;
            NewButton          = page.GetByRole(AriaRole.Menuitem, new() { Name = "New",           Exact = true });
            SaveButton         = page.GetByRole(AriaRole.Menuitem, new() { Name = "Save (CTRL+S)" });
            SaveAndCloseButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "Save & Close"  });
        }


        // ── Basic Playwright wrappers ─────────────────────────────────────────
        public async Task WaitForElementAsync(ILocator locator)    => await locator.WaitForAsync();
        public async Task ClickElementAsync(ILocator locator)      => await locator.ClickAsync();
        public async Task FillINputAsync(ILocator locator, string text) => await locator.FillAsync(text);
        public async Task SelectOptionAsync(ILocator locator, string option) => await locator.SelectOptionAsync(option);
        public async Task<bool> IsElementVisibleAsync(ILocator locator) => await locator.IsVisibleAsync();
        public async Task RefreshBrowser() => await _page.ReloadAsync();


        // ── Navigation ────────────────────────────────────────────────────────
        public async Task NavigateToEPPApp()
        {
            // Replace <your-app-url> with the full URL of the Dynamics application under test
            await _page.GotoAsync("<your-app-url>");
        }


        // ── Screenshot helpers ────────────────────────────────────────────────
        public async Task<string> CaptureScreenshotAsync(string featureName, string scenarioName)
        {
            var solutionDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            var screenshotsFolder = Path.Combine(solutionDirectory, "Screenshots", "TestResults");
            var fullPath = Path.Combine(screenshotsFolder, $"{featureName} {DateTime.Now:ddMMyyyy HHmm}");
            Directory.CreateDirectory(fullPath);

            var screenshotPath = Path.Combine(fullPath, $"{scenarioName}_{DateTime.Now:HHmmss}.png");
            await _page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath, FullPage = true });
            return screenshotPath;
        }

        public async Task TaskeScreenshotAsync(string screenshotPath)
            => await _page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });


        // ── Scroll helper ─────────────────────────────────────────────────────
        protected async Task ScrollToBottomAsync()
        {
            await _page.Keyboard.PressAsync("End");
            await Task.Delay(1000);
        }


        // ── Shared ribbon actions ─────────────────────────────────────────────
        protected async Task ClickSaveButtonAsync()
        {
            LoggerHelper.LogInfo("Clicking Save button...");
            await ClickElementAsync(SaveButton);
            await Task.Delay(SaveDelayMs);
        }

        protected async Task ClickSaveAndCloseButtonAsync()
        {
            LoggerHelper.LogInfo("Clicking Save & Close button...");
            await ClickElementAsync(SaveAndCloseButton);
        }


        // ── Shared navigation helpers ─────────────────────────────────────────
        protected async Task NavigateToActiveViewAsync(ILocator navText, ILocator activeViewButton, string entityName)
        {
            LoggerHelper.LogInfo($"Navigating to active {entityName} view...");
            await WaitForElementAsync(navText);
            await ClickElementAsync(navText);
            await WaitForElementAsync(activeViewButton);
            LoggerHelper.LogInfo($"Active {entityName} view loaded successfully");
        }

        protected async Task ClickNewButtonAndWaitForFormAsync(ILocator? formHeading, string entityName)
        {
            LoggerHelper.LogInfo($"Clicking New button to create a new {entityName}...");
            await WaitForElementAsync(NewButton);
            await ClickElementAsync(NewButton);
            if (formHeading != null)
                await WaitForElementAsync(formHeading);
            LoggerHelper.LogInfo($"New {entityName} form loaded successfully");
        }


        // ── Shared field-fill helper ──────────────────────────────────────────
        protected async Task FillTextFieldAndVerifyAsync(ILocator locator, string value, string fieldName)
        {
            LoggerHelper.LogInfo($"Filling {fieldName} field with: {value}");
            await ClickElementAsync(locator);
            await FillINputAsync(locator, value);

            string actual = await locator.InputValueAsync();
            if (actual != value)
            {
                LoggerHelper.LogError($"{fieldName} mismatch. Expected: {value}, Actual: {actual}");
                throw new Exception($"Failed to set {fieldName} field value correctly");
            }

            LoggerHelper.LogInfo($"{fieldName} filled and validated successfully");
        }


        // ── Shared dropdown helper ────────────────────────────────────────────
        protected async Task SelectDropdownOptionAndVerifyAsync(
            ILocator dropdown, ILocator option, string expectedContains, string fieldName)
        {
            LoggerHelper.LogInfo($"Selecting '{expectedContains}' from {fieldName} dropdown...");
            await ClickElementAsync(dropdown);
            await Task.Delay(DropdownDelayMs);
            await ClickElementAsync(option);

            string selected = await dropdown.TextContentAsync() ?? "";
            if (!selected.Contains(expectedContains))
            {
                LoggerHelper.LogError($"{fieldName} selection failed. Expected: {expectedContains}, Actual: {selected}");
                throw new Exception($"Failed to select '{expectedContains}' for {fieldName}");
            }

            LoggerHelper.LogInfo($"{fieldName} '{expectedContains}' selected and validated successfully");
        }


        // ── Shared form-validation helpers ────────────────────────────────────
        protected async Task ValidateMandatoryFieldErrorsAsync(
            List<(string Name, ILocator Error, ILocator? Label)> fields, string entityName)
        {
            LoggerHelper.LogInfo("Validating mandatory field error messages...");
            var failures = new List<string>();

            foreach (var (name, error, label) in fields)
            {
                bool errorVisible = await IsElementVisibleAsync(error);
                if (!errorVisible)
                    failures.Add($"{name} error message missing");

                LoggerHelper.LogInfo($"PASS {name} validation: Error Message={errorVisible}");
            }

            if (failures.Any())
            {
                string summary = string.Join(", ", failures);
                LoggerHelper.LogError($"Validation failures: {summary}");
                await CaptureValidationFailureScreenshot($"{entityName}_Validation_Failure", "Mandatory_Field_Errors");
                throw new Exception($"Mandatory field validation failed: {summary}");
            }

            LoggerHelper.LogInfo("All mandatory field validation messages verified successfully");
        }

        protected async Task ValidateAndCloseFormAsync(ILocator successHeading, string entityName)
        {
            LoggerHelper.LogInfo($"Validating {entityName} save success...");
            await Task.Delay(SaveCompletionDelayMs);
            await WaitForElementAsync(successHeading);
            LoggerHelper.LogInfo($"{entityName} saved successfully");
            await ClickSaveAndCloseButtonAsync();
        }

        protected async Task<bool> ValidateMandatoryFieldIndicator(ILocator fieldLabel)
        {
            try
            {
                string labelText = await fieldLabel.TextContentAsync() ?? "";
                return labelText.Contains("*") || await fieldLabel.GetAttributeAsync("required") != null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogWarning($"Could not validate mandatory field indicator: {ex.Message}");
                return false;
            }
        }

        protected async Task CaptureValidationFailureScreenshot(string featureName, string screenshotName)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                await CaptureScreenshotAsync(featureName, $"{screenshotName}_{timestamp}");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogWarning($"Failed to capture validation failure screenshot: {ex.Message}");
            }
        }
    }
}
```

---

## 6. Framework Architecture

Understanding how the layers interact before writing your first module is essential.

### 6.1 Lifecycle — what runs and when

```
[BeforeTestRun]   → ReportManager.InitializeReport()
                    Creates the HTML report file

[BeforeFeature]   → ReportManager.CreateTest(featureTitle)
                    Adds a feature node to the report

[BeforeScenario]  → new Driver() launches Chromium
                    IPage is registered in the DI container
                    ReportManager.CreateScenario(scenarioTitle)

  [ Each step executes ]

[AfterStep]       → Logs pass/fail to report
                    Captures a screenshot if the step failed

[AfterScenario]   → Logs outcome to report
                    Driver.Dispose() closes the browser

[AfterTestRun]    → ReportManager.FlushReport() writes the HTML file
```

### 6.2 Dependency injection

Reqnroll manages a per-scenario DI container (`IObjectContainer`). In `[BeforeScenario]`, `Hooks.cs` registers the `IPage` instance:

```csharp
_container.RegisterInstanceAs<IPage>(_driver.Page);
```

Any step definition class that declares `IPage` in its constructor receives the same browser page for the lifetime of that scenario — no manual instantiation needed.

### 6.3 Locator strategy — order of preference

Always try these in order, stopping at the first one that works reliably:

| Priority | Strategy | Example |
|---|---|---|
| 1 | ARIA role | `page.GetByRole(AriaRole.Textbox, new() { Name = "Email" })` |
| 2 | Text content | `page.GetByText("Submit")` |
| 3 | CSS attribute | `page.Locator("label[for*='email']")` |
| 4 | XPath | `page.Locator("//input[@id='i0116']")` — last resort only |

---

## 7. Adding a New Module — Walkthrough (Login)

Every module in the framework consists of three files: a **Feature file**, a **POM class**, and a **Step Definitions class**. This section walks through all three using the Login module as the example.

### Step 1 — Write the Feature file

Location: `AutomationRegression/Features/Login.feature`

Feature files describe behaviour in plain English using Gherkin syntax. They contain no C# or Playwright code.

Right-click the `Features` folder → **Add → New Item → Text File**, rename to `Login.feature`.

```gherkin
Feature: Login

Validate login feature

@Login-Successfully
Scenario: Login successfully
    Given I navigate to the EPP app
    And I login with my valid credentials
    Then I am logged in successfully
```

**Rules:**
- Every scenario must have exactly one `@Tag` above it
- Step text must match the binding text in the step definition **exactly** (Reqnroll is case-sensitive)
- Steps describe business behaviour, not UI mechanics (e.g. "I login with my valid credentials", not "I click the blue Sign In button")

### Step 2 — Write the POM class

Location: `AutomationRegression/POM/LoginPOM.cs`

The POM class contains all browser interaction for this module. No assertions or Playwright calls should exist outside this class.

**POM class rules:**
1. Constructor receives `IPage page`, calls `base(page)`, and stores `_page`
2. All locators are declared as `private readonly ILocator` fields at the top
3. All locators are initialised in the constructor — never inline inside a method
4. All public methods are `async Task` or `async Task<T>`
5. Log with `LoggerHelper.LogInfo` at the start and on success; `LoggerHelper.LogError` before throwing
6. Never use `Thread.Sleep` — use `Task.Delay` for fixed waits
7. Never use NUnit `Assert.*` — throw `Exception` with a descriptive message instead

```csharp
using Microsoft.Playwright;

namespace AutomationRegression.POM
{
    public class LoginPOM : BasePageObjects
    {
        private readonly IPage _page;

        // ── Locators ──────────────────────────────────────────────────────────
        private readonly ILocator _emailAddressField;
        private readonly ILocator _nextButton;
        private readonly ILocator _passwordField;
        private readonly ILocator _signinButton;
        private readonly ILocator _yesButton;
        private readonly ILocator _appHeader;

        public LoginPOM(IPage page) : base(page)
        {
            _page = page;

            _emailAddressField = page.Locator("//input[@id='i0116']");

            // The Microsoft login flow reuses the same button element (id='idSIButton9') for
            // both the "Next" step (after email) and the "Sign in" step (after password).
            _nextButton        = page.Locator("//input[@id='idSIButton9']");
            _passwordField     = page.Locator("//input[@id='i0118']");
            _signinButton      = page.Locator("//input[@id='idSIButton9']");

            _yesButton  = page.Locator("//input[@data-report-event='Signin_Submit' and @value='Yes']");

            // Replace the XPath text value with the name shown in the application header breadcrumb
            _appHeader  = page.Locator("//span[@data-id='appBreadCrumbText' and text()='<Your App Name>']");
        }

        public async Task NavigateToEnvironment()
        {
            await NavigateToEPPApp();
        }

        public async Task EnterEmailAddress(string emailAddress)
        {
            LoggerHelper.LogInfo($"Entering email address: {emailAddress}");
            await FillINputAsync(_emailAddressField, emailAddress);
            LoggerHelper.LogInfo("Email address entered successfully.");
        }

        public async Task ClickNextButton()
        {
            LoggerHelper.LogInfo("Clicking Next button...");
            await ClickElementAsync(_nextButton);
            LoggerHelper.LogInfo("Next button clicked.");
        }

        public async Task EnterPassword(string password)
        {
            LoggerHelper.LogInfo("Entering password...");
            await FillINputAsync(_passwordField, password);
            LoggerHelper.LogInfo("Password entered successfully.");
        }

        public async Task ClickSignInButton()
        {
            LoggerHelper.LogInfo("Clicking Sign In button...");
            await ClickElementAsync(_signinButton);
            LoggerHelper.LogInfo("Sign In button clicked.");
        }

        public async Task ClickYesButton()
        {
            LoggerHelper.LogInfo("Clicking Yes (stay signed in) button...");
            await ClickElementAsync(_yesButton);
            LoggerHelper.LogInfo("Yes button clicked.");
        }

        public async Task IsAppVisible()
        {
            LoggerHelper.LogInfo("Checking if the app header is visible...");
            bool isVisible = await IsElementVisibleAsync(_appHeader);
            await Task.Delay(5000);

            if (isVisible)
            {
                LoggerHelper.LogInfo("App is visible — login confirmed.");
            }
            else
            {
                LoggerHelper.LogError("App header is not visible after login.");
                throw new Exception("App header is not visible — login may have failed.");
            }
        }
    }
}
```

### Step 3 — Write the Step Definitions class

Location: `AutomationRegression/StepDefinitions/LoginStepDefinitions.cs`

Step definition methods are thin wrappers. Each one:
1. Calls `LoggerHelper.LogInfo("STEP: ...")` to describe the action
2. Makes a single `await _loginPOM.MethodName()` call
3. Calls `LoggerHelper.LogPass("STEP COMPLETED: ...")` on success
4. Has a `try/catch` that logs the error and re-throws

**Never** put Playwright calls or assertions directly in a step definition.

```csharp
using AutomationRegression.POM;
using Microsoft.Playwright;
using Reqnroll;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly LoginPOM _loginPOM;
        private readonly Credentials _credentials;

        // IPage is injected by Reqnroll's DI container (registered in Hooks.cs BeforeScenario)
        public LoginStepDefinitions(IPage page)
        {
            _loginPOM = new LoginPOM(page);
            _credentials = Credentials.LoadFromProject();

            LoggerHelper.LogInfo($"Credentials loaded - Email: {_credentials.Email}");
        }

        [Given("I navigate to the EPP app")]
        public async Task GivenINavigateToTheApp()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to the app...");
                await _loginPOM.NavigateToEnvironment();
                LoggerHelper.LogPass("STEP COMPLETED: Successfully navigated to the app");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: App navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I login with my valid credentials")]
        public async Task GivenILoginWithMyValidCredentials()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Logging in with valid credentials...");
                await _loginPOM.EnterEmailAddress(_credentials.Email);
                await _loginPOM.ClickNextButton();
                await _loginPOM.EnterPassword(_credentials.Password);
                await _loginPOM.ClickSignInButton();
                await Task.Delay(15000);   // wait for Microsoft authentication redirect
                await _loginPOM.ClickYesButton();
                await Task.Delay(15000);   // wait for the application to fully load
                LoggerHelper.LogPass("STEP COMPLETED: Successfully logged in");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Login - {ex.Message}");
                throw;
            }
        }

        [Then("I am logged in successfully")]
        public async Task ThenIAmLoggedInSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Verifying app is visible after login...");
                await _loginPOM.IsAppVisible();
                LoggerHelper.LogPass("STEP COMPLETED: App is visible — login confirmed");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Login verification - {ex.Message}");
                throw;
            }
        }
    }
}
```

### Summary — what you create per module

| File | Location | Contains |
|---|---|---|
| `Login.feature` | `Features/` | Gherkin scenarios with `@Tags` |
| `LoginPOM.cs` | `POM/` | All locators and browser interaction methods |
| `LoginStepDefinitions.cs` | `StepDefinitions/` | Thin step wrappers that call POM methods |

To add a new module (e.g. Accounts), follow the same three steps — feature file, POM class, step definitions class — using the names `Accounts.feature`, `AccountPOM.cs`, and `AccountsStepDefinitions.cs`.

---

## 8. Running the Tests

### 8.1 From Visual Studio — Test Explorer

1. Build the solution: **Build → Build Solution** (`Ctrl+Shift+B`)
2. Open Test Explorer: **Test → Test Explorer**
3. All discovered scenarios appear in the tree
4. Right-click a scenario or a feature node → **Run**

To run a specific scenario by tag, use the search box in Test Explorer and filter by the tag name (e.g. `Login-Successfully`).

### 8.2 From the command line

Navigate to the solution root and run:

```
dotnet test
```

To run only scenarios with a specific tag:

```
dotnet test --filter "Category=Login-Successfully"
```

To run with the `.runsettings` file explicitly:

```
dotnet test --settings AutomationRegression/test.runsettings
```

### 8.3 Configuring credentials before a run

1. Open `AutomationRegression/POM/credentials.json`
2. Fill in the `password` field with the test account password
3. Save the file — do not commit it

```json
{
  "email": "<your-test-account-email>",
  "password": "your-password-here"
}
```

### 8.4 Activating the runsettings file in Visual Studio

Go to **Test → Configure Run Settings → Select Solution-Wide runsettings File** and browse to `AutomationRegression/test.runsettings`. This only needs to be done once per machine.

---

## 9. Reading the Output

### 9.1 HTML Test Report (ExtentReports)

Location after a test run:

```
AutomationRegression/TestResults/ExtentReport.html
```

Open in any browser. The report is structured as:

```
Feature (top level)
    └── Scenario
            └── Steps (pass ✅ / fail ❌ / info)
                    └── Failure screenshot (attached automatically on step failure)
```

### 9.2 Log files (NLog)

Location:

```
AutomationRegression/bin/Debug/net8.0/logs/YYYY-MM-DD.log
```

A new log file is created per day. Up to 7 days of archived logs are kept. All `LoggerHelper` calls write here with a timestamp and level prefix:

```
2026-03-02 10:15:32|INFO|STEP: Navigating to the app...
2026-03-02 10:15:44|PASS|STEP COMPLETED: Successfully navigated to the app
2026-03-02 10:16:02|ERROR|STEP FAILED: Login - Element not found
```

### 9.3 Screenshots

Two locations are used:

| Source | Location | Trigger |
|---|---|---|
| `Hooks.cs` (`[AfterStep]`) | `TestResults/Screenshots/` | Any step that fails |
| `BasePageObjects.CaptureScreenshotAsync` | `Screenshots/TestResults/` | Called from POM validation helpers |

Screenshots are named with a timestamp and automatically attached to the HTML report when captured by `Hooks.cs`.

---

## 10. Quick-Reference Conventions

### Naming rules

| Item | Convention | Example |
|---|---|---|
| POM class | `{Entity}POM` | `AccountPOM` |
| POM file | `{Entity}POM.cs` | `AccountPOM.cs` |
| Step definition class | `{Entity}StepDefinitions` | `AccountStepDefinitions` |
| Step definition file | `{Entity}sStepDefinitions.cs` | `AccountsStepDefinitions.cs` |
| Feature file | `{Entities}.feature` | `Accounts.feature` |
| Scenario tag | `@{Action}{Entity}-{Description}` | `@CreateAccount-ValidateMandatoryFields` |
| Step binding text | Sentence-case, matches Gherkin exactly | `"I Navigate to the active Accounts view"` |

### Do / Don't

| Do | Don't |
|---|---|
| Declare all locators as `private readonly ILocator` in the constructor | Define locators inline inside methods |
| Use `Task.Delay` for fixed waits | Use `Thread.Sleep` |
| Throw `Exception` with a descriptive message on assertion failure | Use `NUnit.Assert.*` in POM classes |
| Call `LoggerHelper` for all output | Call `Console.WriteLine` or `ReportManager` directly from POM or step classes |
| Inherit every POM class from `BasePageObjects` | Create a POM class that does not inherit `BasePageObjects` |
| Re-throw exceptions after logging in step definitions | Swallow exceptions silently |
| Include a `Background` block for login steps shared across scenarios | Repeat login steps in every scenario |
| Tag every scenario with exactly one `@Tag` | Create a scenario without a tag |
| Leave the `password` field empty in `credentials.json` before committing | Commit `credentials.json` with a populated password |
