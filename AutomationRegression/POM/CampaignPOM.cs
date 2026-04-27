using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class CampaignPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _campaignsText;
        private readonly ILocator _activeCampaignsButton;

        // Form Elements
        private readonly ILocator _nameTextBox;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _nameFieldLabel;

        // Validation Message Elements
        private readonly ILocator _nameRequiredValidation;

        // Success Elements and Form State Changes
        private readonly ILocator _campaignSavedHeading;

        public CampaignPOM(IPage page) : base(page)
        {
            // Initialize Navigation and Menu locators
            _campaignsText = page.GetByText("Campaigns");
            _activeCampaignsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Campaigns" });

            // Initialize Form locators
            _nameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Name" });

            // Field labels for mandatory indicators only
            _nameFieldLabel = page.Locator("label[for*='name']");

            // Initialize validation message locators
            _nameRequiredValidation = page.GetByText("Name: Required fields must be");

            // Initialize success locators
            _campaignSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation test campaign" });
        }

        public async Task NavigateToActiveCampaignView()
        {
            await NavigateToActiveViewAsync(_campaignsText, _activeCampaignsButton, "Campaign");
        }

        public async Task ClickNewButton()
        {
            // Campaign form loads without an explicit heading — pass null for formHeading
            await ClickNewButtonAndWaitForFormAsync(null, "Campaign");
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
                ("Name", _nameRequiredValidation, _nameFieldLabel),
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Campaign");
        }

        public async Task FillNameField(string name)
        {
            await FillTextFieldAndVerifyAsync(_nameTextBox, name, "Name");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            await FillNameField("Automation test campaign");

            await ValidateAllFieldsPopulated();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_campaignSavedHeading, "Campaign");
        }

        public async Task NavigateToCampaignForm()
        {
            LoggerHelper.LogInfo("Navigating to campaign form...");
            await NavigateToActiveCampaignView();
            await ClickNewButton();
            LoggerHelper.LogInfo("Successfully navigated to campaign form");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task ValidateAllFieldsPopulated()
        {
            string nameValue = await _nameTextBox.InputValueAsync();

            if (string.IsNullOrEmpty(nameValue))
                throw new Exception("Fields not populated correctly: Name");

            LoggerHelper.LogInfo("PASS All mandatory fields validated as populated correctly");
        }
    }
}
