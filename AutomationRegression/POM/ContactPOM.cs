using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class ContactPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _contactsNavItem;
        private readonly ILocator _newContactButton;

        // Form Elements
        private readonly ILocator _firstNameTextBox;
        private readonly ILocator _surnameTextBox;
        private readonly ILocator _emailTextBox;
        private readonly ILocator _primaryAccountSearchButton;
        private readonly ILocator _primaryAccountComboBox;
        private readonly ILocator _primaryAccountOption;

        // Validation Message Elements
        private readonly ILocator _firstNameRequiredValidation;
        private readonly ILocator _surnameRequiredValidation;
        private readonly ILocator _emailRequiredValidation;
        private readonly ILocator _phoneRequiredValidation;
        private readonly ILocator _mobileRequiredValidation;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _firstNameFieldLabel;
        private readonly ILocator _surnameFieldLabel;
        private readonly ILocator _emailFieldLabel;
        private readonly ILocator _phoneFieldLabel;

        // Success Elements
        private readonly ILocator _contactSavedHeading;

        public ContactPOM(IPage page) : base(page)
        {
            _contactsNavItem  = page.GetByRole(AriaRole.Treeitem, new() { Name = "Contacts" });

            // Contacts list view New button has a distinct accessible name from the shared NewButton
            _newContactButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "New Create a new Contact" });

            _firstNameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "First Name" });
            _surnameTextBox   = page.GetByRole(AriaRole.Textbox, new() { Name = "Surname" });
            _emailTextBox     = page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });

            // Primary Account lookup — ARIA fallback path: search button → combobox → result
            _primaryAccountSearchButton = page.GetByRole(AriaRole.Button, new() { Name = "Search records for Primary" });
            _primaryAccountComboBox     = page.GetByRole(AriaRole.Combobox, new() { Name = "Primary Account, Lookup" });
            _primaryAccountOption       = page.Locator("[id$='deit_defaultaccount.fieldControl-deit_accountname0_0_0']");

            // Mandatory field validation messages
            _firstNameRequiredValidation = page.GetByText("First Name: Required fields");
            _surnameRequiredValidation   = page.GetByText("Surname: Required fields must");
            _emailRequiredValidation     = page.GetByText("Email: Required fields must");
            _phoneRequiredValidation     = page.GetByText("Phone: Required fields must");
            _mobileRequiredValidation    = page.GetByText("Mobile: Required fields must");

            // Field labels for mandatory indicators only
            _firstNameFieldLabel = page.Locator("label[for*='firstname']");
            _surnameFieldLabel   = page.Locator("label[for*='lastname']");
            _emailFieldLabel     = page.Locator("label[for*='email']");
            _phoneFieldLabel     = page.Locator("label[for*='phone']");

            _contactSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation Test Contact" });
        }

        public async Task NavigateToContactForm()
        {
            LoggerHelper.LogInfo("Navigating to Contacts and opening new contact form...");
            await ClickElementAsync(_contactsNavItem);
            await WaitForElementAsync(_newContactButton);
            await ClickElementAsync(_newContactButton);
            await WaitForElementAsync(_firstNameTextBox);
            LoggerHelper.LogInfo("New Contact form loaded successfully");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            // First Name must be followed by Tab so D365 reveals the Surname field
            await FillTextFieldAndVerifyAsync(_firstNameTextBox, "Automation", "First Name");
            await FillSurnameField("Test Contact");
            await FillTextFieldAndVerifyAsync(_emailTextBox, "123@gmail.com", "Email");
            await SelectPrimaryAccount();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ClickSaveButton()
        {
            await ClickSaveButtonAsync();
        }

        public async Task ValidateAllMandatoryFieldErrors()
        {
            var fields = new List<(string Name, ILocator Error, ILocator? Label)>
            {
                ("First Name", _firstNameRequiredValidation, _firstNameFieldLabel),
                ("Surname",    _surnameRequiredValidation,   _surnameFieldLabel),
                ("Email",      _emailRequiredValidation,     _emailFieldLabel),
                ("Phone",      _phoneRequiredValidation,     _phoneFieldLabel),
                ("Mobile",     _mobileRequiredValidation,    null),
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Contact");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_contactSavedHeading, "Contact");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task FillSurnameField(string surname)
        {
            // Surname is reached via Tab from First Name — direct click does not work reliably in Dynamics
            LoggerHelper.LogInfo($"Filling Surname field with: {surname}");
            await _firstNameTextBox.PressAsync("Tab");
            await FillINputAsync(_surnameTextBox, surname);

            string actual = await _surnameTextBox.InputValueAsync();
            if (actual != surname)
            {
                LoggerHelper.LogError($"Surname field value mismatch. Expected: {surname}, Actual: {actual}");
                throw new Exception("Failed to set Surname field value correctly");
            }

            LoggerHelper.LogInfo("Surname field filled and validated successfully");
        }

        private async Task SelectPrimaryAccount()
        {
            LoggerHelper.LogInfo("Selecting Primary Account 'Automation test account'...");
            await ClickElementAsync(_primaryAccountSearchButton);
            await FillINputAsync(_primaryAccountComboBox, "*automation");
            await ClickElementAsync(_primaryAccountOption);
            LoggerHelper.LogInfo("Primary Account selected successfully");
        }
    }
}
