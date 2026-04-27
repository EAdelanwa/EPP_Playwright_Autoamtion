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
        private readonly ILocator _contactsText;
        private readonly ILocator _activeContactsButton;

        // Form Elements
        private readonly ILocator _newContactHeading;
        private readonly ILocator _firstNameTextBox;
        private readonly ILocator _surnameTextBox;
        private readonly ILocator _emailTextBox;
        private readonly ILocator _phoneTextBox;
        private readonly ILocator _mobileTextBox;
        private readonly ILocator _primaryAccountComboBox;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _firstNameFieldLabel;
        private readonly ILocator _surnameFieldLabel;
        private readonly ILocator _emailFieldLabel;
        private readonly ILocator _phoneFieldLabel;

        // Validation Message Elements
        private readonly ILocator _firstNameRequiredValidation;
        private readonly ILocator _surnameRequiredValidation;
        private readonly ILocator _emailRequiredValidation;
        private readonly ILocator _phoneRequiredValidation;
        private readonly ILocator _mobileRequiredValidation;

        // Account Selection Elements
        private readonly ILocator _universityOfAberdeenOption;
        private readonly ILocator _overlay;

        // Success Elements and Form State Changes
        private readonly ILocator _contactSavedHeading;

        public ContactPOM(IPage page) : base(page)
        {
            // Initialize Navigation and Menu locators
            _contactsText = page.GetByText("Contacts");
            _activeContactsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Contacts" });

            // Initialize Form locators
            _newContactHeading = page.GetByRole(AriaRole.Heading, new() { Name = "New Contact" });
            _firstNameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "First Name" });
            _surnameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Surname" });
            _emailTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Email" });
            _phoneTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Phone" });
            _mobileTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Mobile" });
            _primaryAccountComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Primary Account, Lookup" });

            // Field labels for mandatory indicators only
            _firstNameFieldLabel = page.Locator("label[for*='firstname']");
            _surnameFieldLabel = page.Locator("label[for*='lastname']");
            _emailFieldLabel = page.Locator("label[for*='email']");
            _phoneFieldLabel = page.Locator("label[for*='phone']");

            // Initialize validation message locators
            _firstNameRequiredValidation = page.GetByText("First Name: Required fields");
            _surnameRequiredValidation = page.GetByText("Surname: Required fields must");
            _emailRequiredValidation = page.GetByText("Email: Required fields must");
            _phoneRequiredValidation = page.GetByText("Phone: Required fields must");
            _mobileRequiredValidation = page.GetByText("Mobile: Required fields must");

            // Account selection elements
            _universityOfAberdeenOption = page.GetByText("University Of Aberdeen");
            _overlay = page.Locator(".ms-Overlay");

            // Initialize success locators
            _contactSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Test automation contact" });
        }

        public async Task NavigateToActiveContactView()
        {
            await NavigateToActiveViewAsync(_contactsText, _activeContactsButton, "Contact");
        }

        public async Task ClickNewButton()
        {
            await ClickNewButtonAndWaitForFormAsync(_newContactHeading, "Contact");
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
                ("First Name", _firstNameRequiredValidation, _firstNameFieldLabel),
                ("Surname",    _surnameRequiredValidation,   _surnameFieldLabel),
                ("Email",      _emailRequiredValidation,     _emailFieldLabel),
                ("Phone",      _phoneRequiredValidation,     _phoneFieldLabel),
                ("Mobile",     _mobileRequiredValidation,    null),  // No dedicated label locator
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Contact");
        }

        public async Task FillFirstNameField(string firstName)
        {
            await FillTextFieldAndVerifyAsync(_firstNameTextBox, firstName, "First Name");
        }

        public async Task FillSurnameField(string surname)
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

        public async Task FillEmailField(string email)
        {
            await FillTextFieldAndVerifyAsync(_emailTextBox, email, "Email");
        }

        public async Task FillPhoneField(string phone)
        {
            await FillTextFieldAndVerifyAsync(_phoneTextBox, phone, "Phone");
        }

        public async Task FillMobileField(string mobile)
        {
            // Mobile is reached via Tab from Phone — direct click does not work reliably in Dynamics
            LoggerHelper.LogInfo($"Filling Mobile field with: {mobile}");
            await _phoneTextBox.PressAsync("Tab");
            await FillINputAsync(_mobileTextBox, mobile);

            string actual = await _mobileTextBox.InputValueAsync();
            if (actual != mobile)
            {
                LoggerHelper.LogError($"Mobile field value mismatch. Expected: {mobile}, Actual: {actual}");
                throw new Exception("Failed to set Mobile field value correctly");
            }

            LoggerHelper.LogInfo("Mobile field filled and validated successfully");
        }

        public async Task SelectPrimaryAccount()
        {
            LoggerHelper.LogInfo("Selecting Primary Account...");

            try
            {
                if (await IsElementVisibleAsync(_overlay))
                {
                    await ClickElementAsync(_overlay);
                    await Task.Delay(500);
                }

                await ClickElementAsync(_primaryAccountComboBox);
                await FillINputAsync(_primaryAccountComboBox, "university");
                await Task.Delay(500);
                await ClickElementAsync(_universityOfAberdeenOption);

                LoggerHelper.LogInfo("Primary Account selected successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"Primary Account selection failed: {ex.Message}");
                throw;
            }
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            await FillFirstNameField("Test automation contact");
            await FillSurnameField("Automation Junior");
            await FillEmailField("123@gmail.com");
            await FillPhoneField("07729302913");
            await FillMobileField("04938392019");
            await SelectPrimaryAccount();

            await ValidateAllFieldsPopulated();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_contactSavedHeading, "Contact");
        }

        public async Task NavigateToContactForm()
        {
            LoggerHelper.LogInfo("Navigating to contact form...");
            await NavigateToActiveContactView();
            await ClickNewButton();
            LoggerHelper.LogInfo("Successfully navigated to contact form");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task ValidateAllFieldsPopulated()
        {
            var emptyFields = new List<string>();

            if (string.IsNullOrEmpty(await _firstNameTextBox.InputValueAsync())) emptyFields.Add("First Name");
            if (string.IsNullOrEmpty(await _surnameTextBox.InputValueAsync()))   emptyFields.Add("Surname");
            if (string.IsNullOrEmpty(await _emailTextBox.InputValueAsync()))     emptyFields.Add("Email");
            if (string.IsNullOrEmpty(await _phoneTextBox.InputValueAsync()))     emptyFields.Add("Phone");
            if (string.IsNullOrEmpty(await _mobileTextBox.InputValueAsync()))    emptyFields.Add("Mobile");

            if (emptyFields.Any())
                throw new Exception($"Fields not populated correctly: {string.Join(", ", emptyFields)}");

            LoggerHelper.LogInfo("PASS All mandatory fields validated as populated correctly");
        }
    }
}
