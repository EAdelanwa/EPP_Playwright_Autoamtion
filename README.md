# Playwright Automation Framework

BDD test automation framework for the **Enterprise Project Portal (EPP)** — a Microsoft Dynamics 365 application hosted at `ssedistributedenergyuat.crm11.dynamics.com`.

---

## Tech stack

| Technology | Version | Role |
|---|---|---|
| .NET | 8.0 | Runtime and build toolchain |
| Playwright | 1.55.0 | Browser automation (Chromium, non-headless) |
| Reqnroll | 2.2.1 | BDD / Gherkin framework (SpecFlow successor) |
| NUnit | 3.14.0 | Test runner |
| ExtentReports | 5.0.4 | HTML test reporting |
| NLog | 6.0.3 | File and console logging |

---

## Prerequisites

Install all of the following before attempting to run tests.

### 1. .NET 8.0 SDK

Download and install from [dot.net](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

Verify the installation:

```bash
dotnet --version
# Expected: 8.0.x
```

### 2. Git and Git Bash

Download from [git-scm.com](https://git-scm.com/downloads). During installation, select **Git Bash** as the terminal option.

Verify:

```bash
git --version
```

### 3. Node.js

Required by the Claude Code VS Code extension. Download the LTS release from [nodejs.org](https://nodejs.org).

Verify:

```bash
node --version
```

### 4. Visual Studio Code

Download from [code.visualstudio.com](https://code.visualstudio.com).

### 5. VS Code extensions

Install both extensions from the VS Code Marketplace:

- **C# Dev Kit** — provides C# IntelliSense, build, and Test Explorer support
- **Claude Code** — AI coding assistant used for this project

### 6. Playwright browsers

After cloning the repo and restoring packages (see Getting started below), install the Playwright browser binaries. Run this from a PowerShell terminal in the project root:

```powershell
pwsh AutomationRegression/bin/Debug/net8.0/playwright.ps1 install
```

> If PowerShell is not installed, install it via `winget install Microsoft.PowerShell` or from the [PowerShell GitHub releases page](https://github.com/PowerShell/PowerShell/releases).

---

## Getting started

### 1. Clone the repository

```bash
git clone <repository-url>
cd Playwrightautomationtemplate-master
```

### 2. Open in VS Code

```bash
code .
```

### 3. Restore NuGet packages

```bash
dotnet restore AutomationRegression/AutomationRegression.sln
```

### 4. Build the project

```bash
dotnet build AutomationRegression/AutomationRegression.sln
```

### 5. Set your credentials

Open `AutomationRegression/POM/credentials.json` and fill in the `password` field:

```json
{
  "email": "ent-powerapps-playwright@sse.com",
  "password": "your-password-here"
}
```

> **Never commit this file with the password populated.** The password field is intentionally left empty in source control.

### 6. Install Playwright browsers

```powershell
pwsh AutomationRegression/bin/Debug/net8.0/playwright.ps1 install
```

### 7. Run the tests

```bash
dotnet test AutomationRegression/AutomationRegression.sln --settings AutomationRegression/test.runsettings
```

A Chromium browser window will open and the tests will run non-headlessly. Logs appear in the terminal in real time.

---

## Project structure

```
Playwrightautomationtemplate-master/
├── AutomationRegression/
│   ├── Drivers/
│   │   └── Driver.cs                   # Launches Chromium and exposes IPage
│   ├── POM/
│   │   ├── BasePageObjects.cs          # Shared Playwright helpers (base class)
│   │   ├── LoginPOM.cs                 # Microsoft login page interactions
│   │   ├── AccountPOM.cs               # Accounts module interactions
│   │   ├── CampaignPOM.cs              # Campaigns module interactions
│   │   ├── ContactPOM.cs               # Contacts module interactions
│   │   ├── LeadPOM.cs                  # Leads module interactions
│   │   ├── PortfolioPOM.cs             # Portfolios module interactions
│   │   └── credentials.json            # Login credentials (password left empty in source control)
│   ├── StepDefinitions/
│   │   ├── LoginStepDefinitions.cs     # Login step bindings
│   │   ├── AccountsStepDefinitions.cs  # Account step bindings
│   │   ├── CampaignStepDefinitions.cs  # Campaign step bindings
│   │   ├── ContactsStepDefinitions.cs  # Contact step bindings
│   │   ├── LeadStepDefinitions.cs      # Lead step bindings
│   │   └── PortfolioStepDefinitions.cs # Portfolio step bindings
│   ├── Features/
│   │   ├── Login.feature               # Login scenario
│   │   ├── Accounts.feature            # Account scenarios
│   │   ├── Campaign.feature            # Campaign scenarios
│   │   ├── Contacts.feature            # Contact scenarios
│   │   ├── Lead.feature                # Lead scenarios
│   │   └── Portfolio.feature           # Portfolio scenarios
│   ├── Support/
│   │   ├── ReportManager.cs            # ExtentReports HTML report lifecycle
│   │   ├── TestRunModel.cs             # Test run metadata model
│   │   └── ExtentHtmlReporter.cs       # Report configuration
│   ├── Hooks.cs                        # Reqnroll hooks: DI wiring, reporting, screenshots
│   ├── Credentials.cs                  # Loads credentials.json at runtime
│   ├── LoggerHelper.cs                 # Static logging facade (NLog + ExtentReports)
│   ├── NLog.config                     # Log targets: console + rolling daily file
│   ├── test.runsettings                # dotnet test configuration
│   └── AutomationRegression.csproj     # Project file and NuGet references
└── AutomationRegression.sln            # Solution file
```

**Generated at runtime (not committed):**

| Path | Contents |
|---|---|
| `TestResults/ExtentReport.html` | HTML test report |
| `TestResults/Screenshots/` | Failure screenshots captured by Hooks.cs |
| `Screenshots/TestResults/` | Debug screenshots captured by POM classes |
| `logs/{date}.log` | NLog rolling daily log files |

---

## How to run tests

### Using Test Explorer in VS Code

1. Open VS Code.
2. Click the **Testing** icon in the Activity Bar (beaker icon).
3. Click **Run All Tests**, or expand the tree to run a specific scenario.

> The C# Dev Kit extension is required for Test Explorer to discover tests.

### Using the command line

Run all tests:

```bash
dotnet test AutomationRegression/AutomationRegression.sln --settings AutomationRegression/test.runsettings
```

Run with verbose output:

```bash
dotnet test AutomationRegression/AutomationRegression.sln --settings AutomationRegression/test.runsettings --logger "console;verbosity=detailed"
```

---

## How to run a specific test by tag

Each scenario is tagged with a single `@Tag` in its feature file, for example `@CreateAccount-ValidateMandatoryFields`.

Run a specific tagged scenario:

```bash
dotnet test AutomationRegression/AutomationRegression.sln --settings AutomationRegression/test.runsettings --filter "TestCategory=CreateAccount-ValidateMandatoryFields"
```

Run all scenarios for a module (partial match):

```bash
dotnet test AutomationRegression/AutomationRegression.sln --settings AutomationRegression/test.runsettings --filter "TestCategory~CreateAccount"
```

Available tags:

| Tag | Scenario |
|---|---|
| `@Login-Successfully` | Successful login |
| `@CreateAccount-ValidateMandatoryFields` | Account mandatory field validation |
| `@CreateAccount-SuccessfullySave` | Successfully save an account |
| `@CreateCampaign-ValidateMandatoryFields` | Campaign mandatory field validation |
| `@CreateCampaign-SuccessfullySave` | Successfully save a campaign |
| `@CreateContact-ValidateMandatoryFields` | Contact mandatory field validation |
| `@CreateContact-SuccessfullySave` | Successfully save a contact |
| `@CreateLead-ValidateMandatoryFields` | Lead mandatory field validation |
| `@CreateLead-SuccessfullySave` | Successfully save a lead |
| `@CreatePortfolio-ValidateMandatoryFields` | Portfolio mandatory field validation |
| `@CreatePortfolio-SuccessfullySave` | Successfully save a portfolio |

---

## Reporting

After a test run, two output locations are generated:

### HTML report

`TestResults/ExtentReport.html`

Open this file in any browser. It shows each feature, scenario, and step with pass/fail status, timestamps, and failure screenshots attached inline.

### Logs

`logs/{yyyy-MM-dd}.log`

NLog writes a rolling daily log file. Each log entry includes a timestamp, level (`[INFO]`, `[PASS]`, `[WARNING]`, `[ERROR]`), and message. The same output is also printed to the terminal during the test run.

### Screenshots

- **Failure screenshots** are captured automatically by `Hooks.cs` on any step failure and saved to `TestResults/Screenshots/`.
- **Validation failure screenshots** are captured by POM classes when mandatory field validation fails and saved to `Screenshots/TestResults/{FeatureName} {timestamp}/`.

---

## Adding new tests

Before writing any new feature files, step definitions, or POM classes, read [CLAUDE.md](CLAUDE.md).

It documents:

- Naming conventions for all file types
- The required step definition template (try/catch, log prefixes, single POM delegation)
- POM class conventions (constructor pattern, locator grouping, locator strategy order)
- Feature file conventions (Background block, one tag per scenario, two standard scenarios per module)
- What NOT to do (inline locators, Thread.Sleep, swallowed exceptions, direct ReportManager calls, and more)

The short version for adding a new module:

1. Create `POM/{Entity}POM.cs` inheriting from `BasePageObjects`.
2. Create `StepDefinitions/{Entity}sStepDefinitions.cs` with `[Binding]`.
3. Create `Features/{Entities}.feature` with a `Background` block and two standard scenarios.
4. All three files must follow the patterns in `CLAUDE.md` exactly.

---

## Common issues and fixes

### Playwright browser install error

**Symptom:** Tests fail immediately with an error about a missing browser executable or `playwright.ps1` not found.

**Fix:** You must build the project before the `playwright.ps1` script exists. Run in order:

```bash
dotnet build AutomationRegression/AutomationRegression.sln
pwsh AutomationRegression/bin/Debug/net8.0/playwright.ps1 install
```

If `pwsh` is not recognised, install PowerShell first:

```powershell
winget install Microsoft.PowerShell
```

---

### Git Bash not found

**Symptom:** VS Code terminal or Claude Code cannot find `bash`, or Git commands are not recognised.

**Fix:** Ensure Git was installed with the **Git Bash** option selected. After installation, set Git Bash as the default terminal in VS Code:

1. Open VS Code settings (`Ctrl+,`).
2. Search for `terminal.integrated.defaultProfile.windows`.
3. Set the value to `Git Bash`.

---

### Tests fail immediately with "Login failed" or credentials error

**Symptom:** The first scenario step fails with an error about empty credentials or a login timeout.

**Fix:** The `password` field in `AutomationRegression/POM/credentials.json` is empty in source control. Open the file and fill it in:

```json
{
  "email": "ent-powerapps-playwright@sse.com",
  "password": "your-password-here"
}
```

Do not commit this change.
