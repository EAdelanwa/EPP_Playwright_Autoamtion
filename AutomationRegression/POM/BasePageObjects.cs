using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class BasePageObjects
    {
        private readonly IPage _page;
        private readonly string _appUrl;

        // ── Timing constants ──────────────────────────────────────────────────
        private const int SaveDelayMs = 1000;
        private const int DropdownDelayMs = 500;
        private const int SaveCompletionDelayMs = 2000;

        // ── Shared ribbon locators (identical selector across all Dynamics forms) ──
        protected readonly ILocator NewButton;
        protected readonly ILocator SaveButton;
        protected readonly ILocator SaveAndCloseButton;

        public BasePageObjects(IPage page)
        {
            _page = page;
            _appUrl = Credentials.LoadFromProject().AppUrl;

            NewButton          = page.GetByRole(AriaRole.Menuitem, new() { Name = "New",           Exact = true });
            SaveButton         = page.GetByRole(AriaRole.Menuitem, new() { Name = "Save (CTRL+S)" });
            SaveAndCloseButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "Save & Close"  });
        }


        // ── Screenshot helpers ────────────────────────────────────────────────
        public async Task<string> CaptureScreenshotAsync(string featureName, string scenarioName)
        {
            // Create screenshot directory structure
            var solutionDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            var screenshotsFolder = Path.Combine(solutionDirectory, "Screenshots", "TestResults");
            var timestamp = DateTime.Now.ToString("ddMMyyyy HHmm");
            var featureFolder = $"{featureName} {timestamp}";
            var fullPath = Path.Combine(screenshotsFolder, featureFolder);

            Directory.CreateDirectory(fullPath);

            var screenshotName = $"{scenarioName}_{DateTime.Now:HHmmss}.png";
            var screenshotPath = Path.Combine(fullPath, screenshotName);

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true
            });

            return screenshotPath;
        }

        public async Task TaskeScreenshotAsync(string screenshotPath)
        {
            await _page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
        }


        // ── Navigation ────────────────────────────────────────────────────────
        public async Task NavigateToEPPApp()
        {
            await _page.GotoAsync(_appUrl);
        }

        public async Task RefreshBrowser()
        {
            await _page.ReloadAsync();
        }


        // ── Basic Playwright wrappers ─────────────────────────────────────────
        public async Task WaitForElementAsync(ILocator locator)
        {
            await locator.WaitForAsync();
        }

        public async Task ClickElementAsync(ILocator locator)
        {
            await locator.ClickAsync();
        }

        public async Task FillINputAsync(ILocator locator, string text)
        {
            await locator.FillAsync(text);
        }

        public async Task SelectOptionAsync(ILocator locator, string option)
        {
            await locator.SelectOptionAsync(option);
        }

        public async Task<bool> IsElementVisibleAsync(ILocator locator)
        {
            return await locator.IsVisibleAsync();
        }


        // ── Lookup result locator pattern ─────────────────────────────────────
        // GetByText() for lookup results matches signed-in user names in the D365 header.
        // Always target the lookup result element by data-id scoped to the results panel:
        //   page.Locator("[data-id='deit_field.fieldControl-LookupResultsDropdown_deit_field_selected_tag_text']").First
        // Or use CSS ends-with on the id to target the first result row:
        //   page.Locator("[id$='deit_field.fieldControl-LookupResultsDropdown_deit_field_N_selected_tag_text_0']")


        // ── Scroll helpers ────────────────────────────────────────────────────

        /// <summary>
        /// Presses the End key to scroll the current scroll container to the bottom.
        /// Use before interacting with fields in lower form sections that Dynamics
        /// lazy-renders only when they enter the viewport.
        /// </summary>
        protected async Task ScrollToBottomAsync()
        {
            await _page.Keyboard.PressAsync("End");
            await Task.Delay(1000);
        }


        // ── Shared ribbon actions ─────────────────────────────────────────────

        /// <summary>Clicks the ribbon Save button and waits briefly for validation messages to appear.</summary>
        protected async Task ClickSaveButtonAsync()
        {
            LoggerHelper.LogInfo("Clicking Save button...");
            await ClickElementAsync(SaveButton);
            await Task.Delay(SaveDelayMs);
        }

        /// <summary>Clicks the ribbon Save &amp; Close button.</summary>
        protected async Task ClickSaveAndCloseButtonAsync()
        {
            LoggerHelper.LogInfo("Clicking Save & Close button...");
            await ClickElementAsync(SaveAndCloseButton);
        }


        // ── Shared navigation helpers ─────────────────────────────────────────

        /// <summary>Clicks the sidebar navigation text then waits for the active-view button to appear.</summary>
        protected async Task NavigateToActiveViewAsync(
            ILocator navText, ILocator activeViewButton, string entityName)
        {
            LoggerHelper.LogInfo($"Navigating to active {entityName} view...");
            await WaitForElementAsync(navText);
            await ClickElementAsync(navText);
            await WaitForElementAsync(activeViewButton);
            LoggerHelper.LogInfo($"Active {entityName} view loaded successfully");
        }

        /// <summary>
        /// Clicks the New ribbon button and, if <paramref name="formHeading"/> is provided,
        /// waits for the new-form heading to confirm the form has loaded.
        /// </summary>
        protected async Task ClickNewButtonAndWaitForFormAsync(
            ILocator? formHeading, string entityName)
        {
            LoggerHelper.LogInfo($"Clicking New button to create a new {entityName}...");
            await WaitForElementAsync(NewButton);
            await ClickElementAsync(NewButton);

            if (formHeading != null)
                await WaitForElementAsync(formHeading);

            LoggerHelper.LogInfo($"New {entityName} form loaded successfully");
        }


        // ── Shared field-fill helper ──────────────────────────────────────────

        /// <summary>
        /// Clicks <paramref name="locator"/>, fills it with <paramref name="value"/>,
        /// reads it back and throws if the value does not match.
        /// </summary>
        protected async Task FillTextFieldAndVerifyAsync(
            ILocator locator, string value, string fieldName)
        {
            LoggerHelper.LogInfo($"Filling {fieldName} field with: {value}");
            await ClickElementAsync(locator);
            await FillINputAsync(locator, value);

            string actual = await locator.InputValueAsync();
            if (actual != value)
            {
                LoggerHelper.LogError($"{fieldName} field value mismatch. Expected: {value}, Actual: {actual}");
                throw new Exception($"Failed to set {fieldName} field value correctly");
            }

            LoggerHelper.LogInfo($"{fieldName} field filled and validated successfully");
        }


        // ── Shared dropdown helper ────────────────────────────────────────────

        /// <summary>
        /// Clicks <paramref name="dropdown"/>, waits briefly, clicks <paramref name="option"/>,
        /// then verifies the dropdown text contains <paramref name="expectedContains"/>.
        /// </summary>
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
                LoggerHelper.LogError($"{fieldName} selection failed. Expected to contain: {expectedContains}, Actual: {selected}");
                throw new Exception($"Failed to select '{expectedContains}' for {fieldName}");
            }

            LoggerHelper.LogInfo($"{fieldName} '{expectedContains}' selected and validated successfully");
        }


        // ── Shared form-validation helpers ───────────────────────────────────

        /// <summary>
        /// Checks that every field in <paramref name="fields"/> shows its error message locator,
        /// aggregates failures and throws a single exception if any are missing.
        /// </summary>
        protected async Task ValidateMandatoryFieldErrorsAsync(
            List<(string Name, ILocator Error, ILocator? Label)> fields,
            string entityName)
        {
            LoggerHelper.LogInfo("Validating mandatory field error messages...");

            var failures = new List<string>();

            foreach (var (name, error, label) in fields)
            {
                bool errorVisible = await IsElementVisibleAsync(error);
                bool hasMandatoryIndicator = label != null
                    ? await ValidateMandatoryFieldIndicator(label)
                    : false;

                if (!errorVisible)
                    failures.Add($"{name} error message missing");

                LoggerHelper.LogInfo(
                    $"PASS {name} validation: Error Message={errorVisible}, Mandatory Indicator={hasMandatoryIndicator}");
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

        /// <summary>
        /// Waits for the success heading to appear, then closes the form via Save &amp; Close.
        /// Combines the "validate save" and "close form" actions into one POM-level composite.
        /// </summary>
        protected async Task ValidateAndCloseFormAsync(ILocator successHeading, string entityName)
        {
            LoggerHelper.LogInfo($"Validating {entityName} save success...");
            await Task.Delay(SaveCompletionDelayMs);
            await WaitForElementAsync(successHeading);
            LoggerHelper.LogInfo($"{entityName} saved successfully - validation criteria met");

            await ClickSaveAndCloseButtonAsync();
        }


        // ── Mandatory-field indicator check ──────────────────────────────────
        protected async Task<bool> ValidateMandatoryFieldIndicator(ILocator fieldLabel)
        {
            try
            {
                string labelText = await fieldLabel.TextContentAsync() ?? "";
                bool hasAsterisk = labelText.Contains("*");
                bool hasRequiredAttribute = await fieldLabel.GetAttributeAsync("required") != null;
                return hasAsterisk || hasRequiredAttribute;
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
