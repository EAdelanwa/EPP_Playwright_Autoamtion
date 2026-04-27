# CLAUDE.md — Playwright Automation Template

This file describes the architecture, conventions, and rules for this project.
Read this before making any changes.

---

## Project Overview

A .NET 8.0 BDD test automation framework for an Enterprise Project Portal (EPP)
built on Microsoft Dynamics 365. It uses Playwright for browser automation,
Reqnroll (the SpecFlow successor) for Gherkin-based BDD, and ExtentReports for
HTML test reporting.

**Tested application:** `ssedistributedenergyuat.crm11.dynamics.com`
**Browser:** Chromium, non-headless

---

## Folder Structure

```
Playwrightautomationtemplate-master/
├── AutomationRegression/
│   ├── Drivers/
│   │   └── Driver.cs                   # Playwright browser + IPage lifecycle
│   ├── POM/
│   │   ├── BasePageObjects.cs          # Base class: shared Playwright helpers
│   │   ├── LoginPOM.cs                 # Login page interactions
│   │   ├── AccountPOM.cs               # Accounts module
│   │   ├── CampaignPOM.cs              # Campaigns module
│   │   ├── ContactPOM.cs               # Contacts module (most complex)
│   │   ├── LeadPOM.cs                  # Leads module
│   │   ├── PortfolioPOM.cs             # Portfolios module
│   │   └── credentials.json            # Runtime login credentials (not committed with password)
│   ├── StepDefinitions/
│   │   ├── LoginStepDefinitions.cs
│   │   ├── AccountsStepDefinitions.cs
│   │   ├── CampaignStepDefinitions.cs
│   │   ├── ContactsStepDefinitions.cs
│   │   ├── LeadStepDefinitions.cs
│   │   └── PortfolioStepDefinitions.cs
│   ├── Features/
│   │   ├── Login.feature
│   │   ├── Accounts.feature
│   │   ├── Campaign.feature
│   │   ├── Contacts.feature
│   │   ├── Lead.feature
│   │   ├── Portfolio.feature
│   │   └── Projects.feature            # Largest feature file (120 lines)
│   ├── Support/
│   │   ├── ReportManager.cs            # ExtentReports HTML report manager
│   │   ├── TestRunModel.cs             # Data model for test run metadata
│   │   └── ExtentHtmlReporter.cs       # Reporter configuration
│   ├── Hooks.cs                        # Reqnroll hooks: DI wiring + reporting
│   ├── Credentials.cs                  # Loads credentials.json at runtime
│   ├── LoggerHelper.cs                 # Static logging facade
│   ├── NLog.config                     # NLog targets (console + rolling file)
│   ├── test.runsettings                # Test runner configuration
│   └── AutomationRegression.csproj
└── AutomationRegression.sln
```

**Output directories (generated at runtime, not committed):**
- `TestResults/ExtentReport.html` — HTML test report
- `TestResults/Screenshots/` — failure screenshots from Hooks.cs
- `Screenshots/TestResults/` — screenshots from BasePageObjects.CaptureScreenshotAsync
- `logs/` — NLog rolling daily log files

---

## NuGet Packages

Defined in [AutomationRegression/AutomationRegression.csproj](AutomationRegression/AutomationRegression.csproj).

| Package | Version | Purpose |
|---|---|---|
| `Microsoft.Playwright.NUnit` | 1.55.0 | Playwright browser automation with NUnit integration |
| `Reqnroll.NUnit` | 2.2.1 | BDD / Gherkin framework (SpecFlow successor), provides `[Binding]`, `IObjectContainer` |
| `NUnit` | 3.14.0 | Test framework |
| `NUnit3TestAdapter` | 4.5.0 | Test discovery in Visual Studio / `dotnet test` |
| `Microsoft.NET.Test.Sdk` | 17.10.0 | Required test host SDK |
| `ExtentReports` | 5.0.4 | HTML test reporting |
| `NLog` | 6.0.3 | Structured file and console logging |
| `Newtonsoft.Json` | 13.0.3 | Deserialising `credentials.json` |

**Target framework:** `net8.0`

---

## POM Inheritance Pattern

### Hierarchy

```
BasePageObjects          (AutomationRegression.POM)
    ├── LoginPOM
    ├── AccountPOM
    ├── CampaignPOM
    ├── ContactPOM
    ├── LeadPOM
    └── PortfolioPOM
```

### BasePageObjects

[AutomationRegression/POM/BasePageObjects.cs](AutomationRegression/POM/BasePageObjects.cs)

Holds a private `IPage` field and exposes shared Playwright wrappers that all
derived POM classes must use instead of calling `IPage` directly:

| Method | Signature |
|---|---|
| `WaitForElementAsync` | `Task WaitForElementAsync(ILocator locator)` |
| `ClickElementAsync` | `Task ClickElementAsync(ILocator locator)` |
| `FillINputAsync` | `Task FillINputAsync(ILocator locator, string text)` *(typo in name — do not rename without updating all callers)* |
| `SelectOptionAsync` | `Task SelectOptionAsync(ILocator locator, string option)` |
| `IsElementVisibleAsync` | `Task<bool> IsElementVisibleAsync(ILocator locator)` |
| `RefreshBrowser` | `Task RefreshBrowser()` |
| `NavigateToEPPApp` | `Task NavigateToEPPApp()` — navigates to the hard-coded EPP entry URL |
| `CaptureScreenshotAsync` | `Task<string> CaptureScreenshotAsync(string featureName, string scenarioName)` |
| `TaskeScreenshotAsync` | `Task TaskeScreenshotAsync(string screenshotPath)` *(typo in name — do not rename without updating callers)* |

### Derived POM class conventions

1. **Constructor:** receive `IPage page`, call `base(page)`, store `_page = page`.
2. **Locators:** declare all locators as `private readonly ILocator` fields at the top
   of the class. Initialise every locator in the constructor — never create locators
   inline inside methods.
3. **Locator grouping:** group fields by purpose with comments, e.g.:
   `// Navigation and Menu Elements`, `// Form Elements`,
   `// Validation Message Elements`, `// Success Elements`.
4. **Public methods:** one method per user action (navigate, click, fill, validate).
   All are `public async Task` or `public async Task<T>`.
5. **Private helpers:** validation helpers (e.g. `ValidateMandatoryFieldIndicator`,
   `ValidateAllFieldsPopulated`, `CaptureValidationFailureScreenshot`) are `private async Task`.
6. **Logging:** call `LoggerHelper.LogInfo(...)` at the start and on success inside
   every public method. Use `LoggerHelper.LogError(...)` immediately before throwing.
7. **Input verification:** after filling a field, read back `InputValueAsync()` and
   throw if it does not match the expected value.
8. **Validation failure:** collect all failures into a `List<string>`, then throw a
   single `Exception` summarising all failures. Never throw one error per field.

### Locator strategy (in order of preference)

1. **ARIA role** — `page.GetByRole(AriaRole.X, new() { Name = "..." })` — preferred
2. **Text** — `page.GetByText("...")`
3. **CSS attribute** — `page.Locator("label[for*='...']")`
4. **XPath** — `page.Locator("//input[@id='...']")` — last resort

---

## Step Definition Structure

[AutomationRegression/StepDefinitions/](AutomationRegression/StepDefinitions/)

Step definitions are **thin orchestration wrappers only**. All Playwright interaction
and assertion logic lives in the POM class. A step definition method contains:

1. `LoggerHelper.LogInfo("STEP: ...")` — describe what the step is doing
2. A single `await _[Entity]POM.MethodName()` call
3. `LoggerHelper.LogPass("STEP COMPLETED: ...")` — confirm success
4. A `try/catch` that logs with `LoggerHelper.LogError("STEP FAILED: ...")` and re-throws

**Template:**

```csharp
[Binding]
public class AccountStepDefinitions
{
    private readonly AccountPOM _accountPOM;

    // IPage is injected by Reqnroll's DI container (registered in Hooks.cs)
    public AccountStepDefinitions(IPage page)
    {
        _accountPOM = new AccountPOM(page);
    }

    [Given("I Navigate to the active Accounts view")]
    public async Task GivenINavigateToTheActiveAccountsView()
    {
        try
        {
            LoggerHelper.LogInfo("STEP: Navigating to active accounts view...");
            await _accountPOM.NavigateToActiveAccountView();
            LoggerHelper.LogPass("STEP COMPLETED: Active accounts view navigation successful");
        }
        catch (Exception ex)
        {
            LoggerHelper.LogError($"STEP FAILED: Active accounts view navigation - {ex.Message}");
            throw;
        }
    }
}
```

### Naming conventions

| Element | Convention | Example |
|---|---|---|
| Step definition class | `{Entity}StepDefinitions` | `AccountStepDefinitions` |
| Step definition file | `{Entity}sStepDefinitions.cs` | `AccountsStepDefinitions.cs` |
| POM class | `{Entity}POM` | `AccountPOM` |
| POM file | `{Entity}POM.cs` | `AccountPOM.cs` |
| Feature file | `{Entities}.feature` | `Accounts.feature` |
| Step binding text | Sentence-case, matches Gherkin exactly | `"I Navigate to the active Accounts view"` |
| Scenario tag | `@{Action}{Entity}-{Description}` | `@CreateAccount-ValidateMandatoryFields` |

---

## Dependency Injection via Hooks.cs

[AutomationRegression/Hooks.cs](AutomationRegression/Hooks.cs)

Reqnroll's `IObjectContainer` is the DI container. The `Hooks` class wires
everything together using the following lifecycle:

### Hook order and responsibilities

```
[BeforeTestRun]     (static)  → ReportManager.InitializeReport()
[BeforeFeature]     (static)  → ReportManager.CreateTest(featureTitle, description)
[BeforeScenario]              → new Driver() → register IPage + Driver into container
                                             → ReportManager.CreateScenario(scenarioTitle)
[AfterStep]                   → log pass/fail to report; capture screenshot on failure
[AfterScenario]               → log scenario outcome; _driver.Dispose()
[AfterTestRun]      (static)  → ReportManager.FlushReport(); print report path
```

### DI registration (BeforeScenario)

```csharp
_driver = new Driver();
_container.RegisterInstanceAs<IPage>(_driver.Page);    // shared across all step defs
_container.RegisterInstanceAs<Driver>(_driver);
```

`IPage` is registered per scenario. Every step definition class that declares
`IPage` in its constructor will receive the same instance for the duration of
that scenario. Do not create `Driver` or `IPage` instances yourself.

### Screenshot on failure

`[AfterStep]` checks `_scenarioContext.TestError`. If non-null it captures a
full-page screenshot and attaches it to the ExtentReports node automatically.
POM classes only need to capture screenshots for detailed validation debugging
(via `CaptureValidationFailureScreenshot`).

---

## Feature File Conventions

[AutomationRegression/Features/](AutomationRegression/Features/)

```gherkin
Feature: Accounts

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateAccount-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create Accounts
    Given I Navigate to the active Accounts view
    And I select the new button to create a new Account
    When I select the save button without populating any data
    Then I should see validation messages for all mandatory fields on the accounts form

@CreateAccount-SuccessfullySave
Scenario: Successfully save an Account
    Given I am on the Account form
    When I populate all mandatory fields with valid data on the account form
    And I select the save button on the account form
    Then The Account should be saved successfully
```

- Every feature uses a `Background` for login steps so they are not repeated per scenario.
- Each scenario has exactly one `@Tag` for selective test runs.
- Each module has two standard scenarios: mandatory field validation and successful save.
- Gherkin step text must match the step binding text exactly (Reqnroll is case-sensitive).
- Steps describe business behaviour, not UI mechanics.

---

## Credentials and Configuration

### Credentials

- **File:** [AutomationRegression/POM/credentials.json](AutomationRegression/POM/credentials.json)
- **Loader:** [AutomationRegression/Credentials.cs](AutomationRegression/Credentials.cs)
- The `password` field is empty in source control. Fill it locally before running.
- `Credentials.LoadFromProject()` resolves the path relative to the `.csproj` file.
- Only `LoginStepDefinitions` reads credentials — no other class should load them.

```json
{
  "email": "ent-powerapps-playwright@sse.com",
  "password": ""
}
```

### Test runner settings

- **File:** [AutomationRegression/test.runsettings](AutomationRegression/test.runsettings)
- Results directory: `$(SolutionDir)\TestResults`
- Session timeout: 1,200,000 ms (20 minutes)
- Logger: TRX format

### NLog

- **File:** [AutomationRegression/NLog.config](AutomationRegression/NLog.config)
- Targets: console and rolling daily file at `logs/{shortdate}.log`
- Max 7 archived files. Min level: Debug.

---

## Logging Pattern

[AutomationRegression/LoggerHelper.cs](AutomationRegression/LoggerHelper.cs)

`LoggerHelper` is a static facade. Call it from both POM methods and step definitions.
Do not call `Console.WriteLine` or `ReportManager` directly from POM or step classes.

| Method | Prefix | Use for |
|---|---|---|
| `LogInfo(message)` | `[INFO]` | Progress messages, field values, navigation |
| `LogPass(message)` | `[PASS]` | Step or assertion success |
| `LogWarning(message)` | `[WARNING]` | Non-fatal issues (e.g. screenshot capture failed) |
| `LogError(message)` | `[ERROR]` | Failures immediately before throwing an exception |

Every call is timestamped: `[LEVEL] yyyy-MM-dd HH:mm:ss - {message}`.
Each call also forwards to `ReportManager` so the HTML report is populated.

---

## Reporting Pattern

[AutomationRegression/Support/ReportManager.cs](AutomationRegression/Support/ReportManager.cs)

- Managed entirely through `Hooks.cs` and `LoggerHelper`.
- Do not call `ReportManager` directly from POM or step definition classes.
- Report hierarchy: **Test** (feature) → **Scenario** → **Steps**
- Output: `TestResults/ExtentReport.html`
- Failure screenshots are attached automatically in the `[AfterStep]` hook.

---

## Driver / Browser Management

[AutomationRegression/Drivers/Driver.cs](AutomationRegression/Drivers/Driver.cs)

- Launches **Chromium in non-headless mode**.
- Exposes a single `IPage` via the `Page` property.
- Implements `IDisposable` — disposed in `[AfterScenario]`. Do not close the browser manually.
- One `Driver` instance per scenario. Do not share across scenarios.

---

## What NOT To Do

### In Step Definitions

- Do NOT put Playwright locator calls or assertions in step methods. All interaction
  goes through a POM method.
- Do NOT create `IPage`, `IBrowser`, or `Driver` instances. Use constructor injection.
- Do NOT swallow exceptions — always `throw` after logging so the scenario is marked failed.
- Do NOT bind the same step text in more than one step definition class.

### In POM Classes

- Do NOT define locators inline inside methods. All locators are `private readonly ILocator`
  fields initialised in the constructor.
- Do NOT use `Thread.Sleep`. Use `Task.Delay` for necessary fixed waits, or
  `WaitForElementAsync` for element-based waits.
- Do NOT use NUnit `Assert.*` for assertions. Throw `Exception` with a descriptive
  message when a condition fails.
- Do NOT call `Console.WriteLine` directly. Use `LoggerHelper`.
- Do NOT call `ReportManager` directly. Use `LoggerHelper`.

### In Feature Files

- Do NOT include UI implementation detail in Gherkin steps (e.g. "click the blue Save button").
- Do NOT skip the `Background` block in any feature that requires login.
- Do NOT create a scenario without a `@Tag`.

### General

- Do NOT commit `credentials.json` with a populated `password` field.
- Do NOT add NuGet packages without updating the table in this file.
- Do NOT create a new POM class that does not inherit from `BasePageObjects`.
- Do NOT manipulate the ExtentReports hierarchy from outside `Hooks.cs` and `LoggerHelper`.
