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
        private readonly ILocator _accountsNavItem;
        private readonly ILocator _newAccountButton;

        // Form Elements
        private readonly ILocator _accountNameTextBox;
        private readonly ILocator _companyRegistrationNumberTextBox;

        // Success Elements
        private readonly ILocator _accountSavedHeading;

        public AccountPOM(IPage page) : base(page)
        {
            _accountsNavItem  = page.GetByRole(AriaRole.Treeitem, new() { Name = "Accounts" });

            // Accounts list view New button has a distinct accessible name from the shared NewButton
            _newAccountButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "New Create a new Account" });

            _accountNameTextBox                  = page.GetByRole(AriaRole.Textbox, new() { Name = "Account Name" });
            _companyRegistrationNumberTextBox     = page.GetByRole(AriaRole.Textbox, new() { Name = "Company Registration Number" });

            _accountSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation test account" });
        }

        public async Task NavigateToAccountForm()
        {
            LoggerHelper.LogInfo("Navigating to Accounts and opening new account form...");
            await ClickElementAsync(_accountsNavItem);
            await WaitForElementAsync(_newAccountButton);
            await ClickElementAsync(_newAccountButton);
            await WaitForElementAsync(_accountNameTextBox);
            LoggerHelper.LogInfo("New Account form loaded successfully");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");
            await FillTextFieldAndVerifyAsync(_accountNameTextBox,              "Automation test account", "Account Name");
            await FillTextFieldAndVerifyAsync(_companyRegistrationNumberTextBox, "qwerty",                 "Company Registration Number");
            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ClickSaveButton()
        {
            await ClickSaveButtonAsync();
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_accountSavedHeading, "Account");
        }
    }
}
