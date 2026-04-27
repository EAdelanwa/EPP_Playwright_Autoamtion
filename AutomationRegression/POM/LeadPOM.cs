using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class LeadPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _leadsText;
        private readonly ILocator _leadsTreeItem;   // Clicked to expand — distinct from _leadsText
        private readonly ILocator _activeLeadsButton;

        // Form Elements
        private readonly ILocator _newLeadHeading;
        private readonly ILocator _nameTextBox;
        private readonly ILocator _sectorComboBox;
        private readonly ILocator _regionComboBox;
        private readonly ILocator _likelihoodToConvertComboBox;

        // Additional Field Labels
        private readonly ILocator _statusFieldLabel;
        private readonly ILocator _likelihoodToConvertFieldLabel;
        private readonly ILocator _mvaFieldLabel;

        // Field Labels for Mandatory Indicator Validation Only
        private readonly ILocator _nameFieldLabel;
        private readonly ILocator _sectorFieldLabel;
        private readonly ILocator _regionFieldLabel;

        // Options for dropdowns
        private readonly ILocator _icpSectorOption;
        private readonly ILocator _otherMidlandsRegionOption;
        private readonly ILocator _heatSectorOption;
        private readonly ILocator _ukWideRegionOption;

        // Status Elements
        private readonly ILocator _statusComboBox;
        private readonly ILocator _lostStatusOption;
        private readonly ILocator _newStatusOption;

        // Lead Promotion Elements
        private readonly ILocator _promoteLeadButton;
        private readonly ILocator _activeDialogTitle;
        private readonly ILocator _activeDialogMessage;
        private readonly ILocator _dialogOkButton;
        private readonly ILocator _promoteLeadBannerMessage;
        private readonly ILocator _projectLinkLabel;
        private readonly ILocator _projectLinkValue;

        // Validation Message Elements
        private readonly ILocator _nameRequiredValidation;
        private readonly ILocator _sectorRequiredValidation;
        private readonly ILocator _regionRequiredValidation;

        // Success Elements and Form State Changes
        private readonly ILocator _leadSavedHeading;

        public LeadPOM(IPage page) : base(page)
        {
            // Initialize Navigation and Menu locators
            _leadsText = page.GetByText("Leads");
            _leadsTreeItem = page.GetByRole(AriaRole.Treeitem, new() { Name = "Leads" }).Locator("div").Nth(3);
            _activeLeadsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Leads" });

            // Initialize Form locators
            _newLeadHeading = page.GetByRole(AriaRole.Heading, new() { Name = "New Lead" });
            _nameTextBox = page.GetByRole(AriaRole.Textbox, new() { Name = "Name" });
            _sectorComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Sector" });
            _regionComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Region" });
            _likelihoodToConvertComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Likelihood To Convert" });

            // Initialize additional field labels
            _statusFieldLabel = page.Locator("[id$='deit_status-field-label']");
            _likelihoodToConvertFieldLabel = page.Locator("[id$='deit_likelihood-field-label']");
            _mvaFieldLabel = page.Locator("[id$='deit_mva-field-label']");

            // Field labels for mandatory indicators only
            _nameFieldLabel = page.Locator("label[for*='name']");
            _sectorFieldLabel = page.Locator("label[for*='sector']");
            _regionFieldLabel = page.Locator("label[for*='region']");

            // Initialize dropdown options
            _icpSectorOption = page.GetByRole(AriaRole.Option, new() { Name = "ICP" });
            _otherMidlandsRegionOption = page.GetByRole(AriaRole.Option, new() { Name = "Other Midlands" });
            _heatSectorOption = page.GetByRole(AriaRole.Option, new() { Name = "Heat" });
            _ukWideRegionOption = page.GetByRole(AriaRole.Option, new() { Name = "UK Wide" });

            // Initialize status locators
            _statusComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Status" });
            _lostStatusOption = page.GetByRole(AriaRole.Option, new() { Name = "Lost" });
            _newStatusOption = page.GetByRole(AriaRole.Option, new() { Name = "New" });

            // Initialize lead promotion locators
            _promoteLeadButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "Promote Lead To Project" });
            _activeDialogTitle = page.Locator("[id^='dialogTitleText_']");
            _activeDialogMessage = page.Locator("[id^='dialogMessageText_']");
            _dialogOkButton = page.GetByRole(AriaRole.Button, new() { Name = "OK" });
            _promoteLeadBannerMessage = page.Locator("#message-PROMOTE_LEAD");
            _projectLinkLabel = page.Locator("[id$='deit_project-field-label']");
            _projectLinkValue = page.Locator("[id$='deit_project.fieldControl-LookupResultsDropdown_deit_project_5_selected_tag_text_0']");

            // Initialize validation message locators
            _nameRequiredValidation = page.GetByText("Name: Required fields must be");
            _sectorRequiredValidation = page.GetByText("Sector: Required fields must");
            _regionRequiredValidation = page.GetByText("Region: Required fields must");

            // Initialize success locators
            _leadSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation Test Lead" });
        }

        public async Task NavigateToActiveLeadView()
        {
            // Leads navigation uses a tree item for the click but a text locator for the wait —
            // this differs from other entities so it is not delegated to NavigateToActiveViewAsync.
            LoggerHelper.LogInfo("Navigating to active lead view...");
            await WaitForElementAsync(_leadsText);
            await ClickElementAsync(_leadsTreeItem);
            await WaitForElementAsync(_activeLeadsButton);
            LoggerHelper.LogInfo("Active Leads view loaded successfully");
        }

        public async Task ClickNewButton()
        {
            await ClickNewButtonAndWaitForFormAsync(_newLeadHeading, "Lead");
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
                ("Name",   _nameRequiredValidation,   _nameFieldLabel),
                ("Sector", _sectorRequiredValidation, _sectorFieldLabel),
                ("Region", _regionRequiredValidation, _regionFieldLabel),
            };

            await ValidateMandatoryFieldErrorsAsync(fields, "Lead");
        }

        public async Task FillNameField(string name)
        {
            await FillTextFieldAndVerifyAsync(_nameTextBox, name, "Name");
        }

        public async Task SelectSectorICP()
        {
            await SelectDropdownOptionAndVerifyAsync(_sectorComboBox, _icpSectorOption, "ICP", "Sector");
        }

        public async Task SelectRegionOtherMidlands()
        {
            await SelectDropdownOptionAndVerifyAsync(_regionComboBox, _otherMidlandsRegionOption, "Other Midlands", "Region");
        }

        public async Task PopulateAllMandatoryFields()
        {
            LoggerHelper.LogInfo("Populating all mandatory fields with valid data...");

            await FillNameField("Automation Test Lead");
            await SelectSectorICP();
            await SelectRegionOtherMidlands();

            await ValidateAllFieldsPopulated();

            LoggerHelper.LogInfo("All mandatory fields populated and validated successfully");
        }

        public async Task ValidateAndCloseForm()
        {
            await ValidateAndCloseFormAsync(_leadSavedHeading, "Lead");
        }

        public async Task NavigateToLeadForm()
        {
            LoggerHelper.LogInfo("Navigating to lead form...");
            await NavigateToActiveLeadView();
            await ClickNewButton();
            LoggerHelper.LogInfo("Successfully navigated to lead form");
        }

        public async Task SelectSectorHeat()
        {
            await SelectDropdownOptionAndVerifyAsync(_sectorComboBox, _heatSectorOption, "Heat", "Sector");
        }

        public async Task SelectRegionUKWide()
        {
            await SelectDropdownOptionAndVerifyAsync(_regionComboBox, _ukWideRegionOption, "UK Wide", "Region");
        }

        public async Task SelectStatusLost()
        {
            LoggerHelper.LogInfo("Selecting Lost as lead status...");
            await ClickElementAsync(_statusComboBox);
            await ClickElementAsync(_lostStatusOption);
            LoggerHelper.LogInfo("Lost status selected");
        }

        public async Task SelectStatusNew()
        {
            LoggerHelper.LogInfo("Selecting New as lead status...");
            await ClickElementAsync(_statusComboBox);
            await ClickElementAsync(_newStatusOption);
            LoggerHelper.LogInfo("New status selected");
        }

        public async Task ValidateLostStatusConfirmationDialog()
        {
            LoggerHelper.LogInfo("Validating lost status confirmation dialog...");
            await _activeDialogMessage.Last.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            string messageText = await _activeDialogMessage.Last.TextContentAsync() ?? "";
            if (!messageText.Contains("You have selected Lost as Status"))
            {
                LoggerHelper.LogError($"Lost status dialog message mismatch. Actual: {messageText}");
                throw new Exception($"Lost status confirmation dialog message not as expected. Actual: {messageText}");
            }
            LoggerHelper.LogPass("Lost status confirmation dialog message validated successfully");
            await ClickElementAsync(_dialogOkButton);
            LoggerHelper.LogInfo("Lost status confirmation dialog dismissed");
        }

        public async Task ConfirmLostStatusDialog()
        {
            LoggerHelper.LogInfo("Confirming lost status dialog...");
            await _activeDialogMessage.Last.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            await ClickElementAsync(_dialogOkButton);
            LoggerHelper.LogPass("Lost status dialog confirmed successfully");
        }

        public async Task SaveLeadForPromotion()
        {
            LoggerHelper.LogInfo("Saving lead before promotion...");
            await ClickSaveButtonAsync();
            await _newLeadHeading.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 15000 });
            LoggerHelper.LogInfo("Lead saved and ready for promotion");
        }

        public async Task ClickPromoteLeadToProject()
        {
            LoggerHelper.LogInfo("Clicking Promote Lead To Project...");
            await WaitForElementAsync(_promoteLeadButton);
            await ClickElementAsync(_promoteLeadButton);
            LoggerHelper.LogInfo("Promote Lead To Project clicked");
        }

        public async Task ValidateCannotPromoteLostLead()
        {
            LoggerHelper.LogInfo("Validating conversion failed dialog...");
            await _activeDialogTitle.Last.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

            string titleText = await _activeDialogTitle.Last.TextContentAsync() ?? "";
            if (!titleText.Contains("Conversion Failed"))
            {
                LoggerHelper.LogError($"Expected 'Conversion Failed' dialog title. Actual: {titleText}");
                throw new Exception($"Expected 'Conversion Failed' dialog title. Actual: {titleText}");
            }

            string messageText = await _activeDialogMessage.Last.TextContentAsync() ?? "";
            if (!messageText.Contains("This lead cannot be promoted because its status is set to Lost"))
            {
                LoggerHelper.LogError($"Conversion failed dialog message mismatch. Actual: {messageText}");
                throw new Exception($"Conversion failed dialog message not as expected. Actual: {messageText}");
            }

            LoggerHelper.LogPass("Conversion failed dialog validated successfully");
            await ClickElementAsync(_dialogOkButton);

            await _promoteLeadBannerMessage.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            string bannerText = await _promoteLeadBannerMessage.TextContentAsync() ?? "";
            if (!bannerText.Contains("Lead conversion failed"))
            {
                LoggerHelper.LogError($"Promotion failure banner message mismatch. Actual: {bannerText}");
                throw new Exception($"Expected failure banner message. Actual: {bannerText}");
            }

            LoggerHelper.LogPass("Lead promotion failure banner validated successfully");
        }

        public async Task ValidateLeadPromotedToProject()
        {
            LoggerHelper.LogInfo("Validating lead promoted dialog...");
            await _activeDialogTitle.Last.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

            string titleText = await _activeDialogTitle.Last.TextContentAsync() ?? "";
            if (!titleText.Contains("Lead Promoted"))
            {
                LoggerHelper.LogError($"Expected 'Lead Promoted' dialog title. Actual: {titleText}");
                throw new Exception($"Expected 'Lead Promoted' dialog title. Actual: {titleText}");
            }

            string messageText = await _activeDialogMessage.Last.TextContentAsync() ?? "";
            if (!messageText.Contains("Lead was successfully converted to a project and deactivated"))
            {
                LoggerHelper.LogError($"Lead promoted dialog message mismatch. Actual: {messageText}");
                throw new Exception($"Lead promoted dialog message not as expected. Actual: {messageText}");
            }

            LoggerHelper.LogPass("Lead promoted dialog validated successfully");
            await ClickElementAsync(_dialogOkButton);

            await _promoteLeadBannerMessage.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            string bannerText = await _promoteLeadBannerMessage.TextContentAsync() ?? "";
            if (!bannerText.Contains("Lead was successfully converted to a project and deactivated"))
            {
                LoggerHelper.LogError($"Lead promotion success banner message mismatch. Actual: {bannerText}");
                throw new Exception($"Expected success banner message. Actual: {bannerText}");
            }
            LoggerHelper.LogPass("Lead promotion success banner validated successfully");

            await _projectLinkLabel.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            LoggerHelper.LogPass("Project Link field label is visible");

            await _projectLinkValue.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            string linkText = await _projectLinkValue.TextContentAsync() ?? "";
            if (!linkText.Contains("Lead to Project automation test"))
            {
                LoggerHelper.LogError($"Project link value mismatch. Actual: {linkText}");
                throw new Exception($"Project link does not contain expected project name. Actual: {linkText}");
            }
            LoggerHelper.LogPass("Project link validated with correct project name");
        }

        public async Task ValidateAdditionalFieldsPresent()
        {
            LoggerHelper.LogInfo("Validating Status, Likelihood To Convert, and MVA fields are present on the lead form...");

            var failures = new List<string>();

            bool statusVisible = await IsElementVisibleAsync(_statusFieldLabel);
            if (!statusVisible) failures.Add("Status field label not visible");
            else LoggerHelper.LogInfo("PASS Status field label is visible");

            bool likelihoodLabelVisible = await IsElementVisibleAsync(_likelihoodToConvertFieldLabel);
            if (!likelihoodLabelVisible) failures.Add("Likelihood To Convert field label not visible");
            else LoggerHelper.LogInfo("PASS Likelihood To Convert field label is visible");

            bool mvaVisible = await IsElementVisibleAsync(_mvaFieldLabel);
            if (!mvaVisible) failures.Add("MVA field label not visible");
            else LoggerHelper.LogInfo("PASS MVA field label is visible");

            bool likelihoodComboVisible = await IsElementVisibleAsync(_likelihoodToConvertComboBox);
            if (!likelihoodComboVisible) failures.Add("Likelihood To Convert combobox not visible");
            else LoggerHelper.LogInfo("PASS Likelihood To Convert combobox is visible");

            if (failures.Any())
            {
                string summary = string.Join(", ", failures);
                LoggerHelper.LogError($"Additional field validation failures: {summary}");
                throw new Exception($"Additional field validation failed: {summary}");
            }

            LoggerHelper.LogPass("Status, Likelihood To Convert, and MVA fields validated successfully");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task ValidateAllFieldsPopulated()
        {
            string nameValue   = await _nameTextBox.InputValueAsync();
            string sectorValue = await _sectorComboBox.TextContentAsync() ?? "";
            string regionValue = await _regionComboBox.TextContentAsync() ?? "";

            var emptyFields = new List<string>();

            if (string.IsNullOrEmpty(nameValue))          emptyFields.Add("Name");
            if (!sectorValue.Contains("ICP"))             emptyFields.Add("Sector (expected ICP)");
            if (!regionValue.Contains("Other Midlands"))  emptyFields.Add("Region (expected Other Midlands)");

            if (emptyFields.Any())
                throw new Exception($"Fields not populated correctly: {string.Join(", ", emptyFields)}");

            LoggerHelper.LogInfo("PASS All mandatory fields validated as populated correctly");
        }
    }
}
