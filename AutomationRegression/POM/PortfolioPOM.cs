using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class PortfolioPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _portfoliosText;
        private readonly ILocator _activePortfoliosButton;

        // Form Elements
        private readonly ILocator _newPortfolioHeading;
        private readonly ILocator _portfolioNameTextBox;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _portfolioNameFieldLabel;

        // Validation Message Elements
        private readonly ILocator _portfolioNameRequiredValidation;

        // Success Elements and Form State Changes
        private readonly ILocator _portfolioSavedHeading;

        public PortfolioPOM(IPage page) : base(page)
        {
            // Initialize Navigation and Menu locators
            _portfoliosText = page.GetByText(".cls-1{fill:none;} Weblink sets Portfolios");
            _activePortfoliosButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Portfolios" });

            // Initialize Form locators
            _newPortfolioHeading = page.GetByRole(AriaRole.Heading, new() { Name = "New Portfolio" });
            _portfolioNameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Portfolio Name" });

            // Field labels for mandatory indicators only
            _portfolioNameFieldLabel = page.Locator("label[for*='name']");

            // Initialize validation message locators
            _portfolioNameRequiredValidation = page.GetByText("Portfolio Name: Required");

            // Initialize success locators
            _portfolioSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation Test Portfolio" });
        }

        public async Task NavigateToActivePortfolioView()
        {
            await NavigateToActiveViewAsync(_portfoliosText, _activePortfoliosButton, "Portfolio");
        }

        public async Task ClickNewButton()
        {
            await ClickNewButtonAndWaitForFormAsync(_newPortfolioHeading, "Portfolio");
        }

        public async Task ClickSaveButton()
        {
            await ClickSaveButtonAsync();
        }

        public async Task ClickSaveAndCloseButton()
        {
            await ClickSaveAndCloseButtonAsync();
        }

        public async Task ValidateAllMandatoryFieldErrors()
        {
            var fields = new List<(string Name, ILocator Error, ILocator? Label)>
            {
                ("Portfolio Name", _portfolioNameRequiredValidation, _portfolioNameFieldLabel),
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Portfolio");
        }

        public async Task FillPortfolioNameField(string portfolioName)
        {
            await FillTextFieldAndVerifyAsync(_portfolioNameTextBox, portfolioName, "Portfolio Name");
        }

        public async Task ClearPortfolioNameField()
        {
            LoggerHelper.LogInfo("Clearing Portfolio Name field...");

            await ClickElementAsync(_portfolioNameTextBox);
            await _portfolioNameTextBox.PressAsync("ControlOrMeta+a");
            await FillINputAsync(_portfolioNameTextBox, "");

            string actualValue = await _portfolioNameTextBox.InputValueAsync();
            if (!string.IsNullOrEmpty(actualValue))
            {
                LoggerHelper.LogError($"Portfolio Name field was not cleared properly. Current value: {actualValue}");
                throw new Exception("Failed to clear portfolio name field");
            }

            LoggerHelper.LogInfo("Portfolio Name field cleared successfully");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            await FillPortfolioNameField("Automation Test Portfolio");

            await ValidateAllFieldsPopulated();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_portfolioSavedHeading, "Portfolio");
        }

        public async Task NavigateToPortfolioForm()
        {
            LoggerHelper.LogInfo("Navigating to portfolio form...");
            await NavigateToActivePortfolioView();
            await ClickNewButton();
            LoggerHelper.LogInfo("Successfully navigated to portfolio form");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task ValidateAllFieldsPopulated()
        {
            string portfolioNameValue = await _portfolioNameTextBox.InputValueAsync();

            if (string.IsNullOrEmpty(portfolioNameValue))
                throw new Exception("Fields not populated correctly: Portfolio Name");

            LoggerHelper.LogInfo("PASS All mandatory fields validated as populated correctly");
        }
    }
}
