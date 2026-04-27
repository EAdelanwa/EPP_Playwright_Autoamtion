using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class AccountPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _accountsText;
        private readonly ILocator _activeAccountsButton;

        // Form Elements
        private readonly ILocator _newAccountHeading;
        private readonly ILocator _accountNameTextBox;
        private readonly ILocator _companyRegistrationNumberTextBox;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _accountNameFieldLabel;
        private readonly ILocator _companyRegistrationNumberFieldLabel;

        // Validation Message Elements
        private readonly ILocator _accountNameRequiredValidation;
        private readonly ILocator _companyRegistrationNumberRequiredValidation;

        // Success Elements and Form State Changes
        private readonly ILocator _accountSavedHeading;

        public AccountPOM(IPage page) : base(page)
        {
            // Initialize Navigation and Menu locators
            _accountsText = page.GetByText("Accounts");
            _activeAccountsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Accounts" });

            // Initialize Form locators
            _newAccountHeading = page.GetByRole(AriaRole.Heading, new() { Name = "New Account" });
            _accountNameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Account Name" });
            _companyRegistrationNumberTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Company Registration Number" });

            // Field labels for mandatory indicators only
            _accountNameFieldLabel = page.Locator("label[for*='name']");
            _companyRegistrationNumberFieldLabel = page.Locator("label[for*='registration']");

            // Initialize validation message locators
            _accountNameRequiredValidation = page.GetByText("Account Name: Required fields");
            _companyRegistrationNumberRequiredValidation = page.GetByText("Company Registration Number:");

            // Initialize success locators
            _accountSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation Test Account" });
        }

        public async Task NavigateToActiveAccountView()
        {
            await NavigateToActiveViewAsync(_accountsText, _activeAccountsButton, "Account");
        }

        public async Task ClickNewButton()
        {
            await ClickNewButtonAndWaitForFormAsync(_newAccountHeading, "Account");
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
                ("Account Name",                  _accountNameRequiredValidation,                  _accountNameFieldLabel),
                ("Company Registration Number",   _companyRegistrationNumberRequiredValidation,    _companyRegistrationNumberFieldLabel),
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Account");
        }

        public async Task FillAccountNameField(string accountName)
        {
            await FillTextFieldAndVerifyAsync(_accountNameTextBox, accountName, "Account Name");
        }

        public async Task FillCompanyRegistrationNumberField(string registrationNumber)
        {
            await FillTextFieldAndVerifyAsync(_companyRegistrationNumberTextBox, registrationNumber, "Company Registration Number");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            await FillAccountNameField("Automation Test Account");
            await FillCompanyRegistrationNumberField("1234567");

            await ValidateAllFieldsPopulated();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_accountSavedHeading, "Account");
        }

        public async Task NavigateToAccountForm()
        {
            LoggerHelper.LogInfo("Navigating to account form...");
            await NavigateToActiveAccountView();
            await ClickNewButton();
            LoggerHelper.LogInfo("Successfully navigated to account form");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task ValidateAllFieldsPopulated()
        {
            string accountNameValue = await _accountNameTextBox.InputValueAsync();
            string registrationNumberValue = await _companyRegistrationNumberTextBox.InputValueAsync();

            var emptyFields = new List<string>();

            if (string.IsNullOrEmpty(accountNameValue))
                emptyFields.Add("Account Name");

            if (string.IsNullOrEmpty(registrationNumberValue))
                emptyFields.Add("Company Registration Number");

            if (emptyFields.Any())
                throw new Exception($"Fields not populated correctly: {string.Join(", ", emptyFields)}");

            LoggerHelper.LogInfo("PASS All mandatory fields validated as populated correctly");
        }
    }
}
