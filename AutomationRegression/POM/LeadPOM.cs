using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class LeadPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _leadsText;
        private readonly ILocator _leadsTreeItem;
        private readonly ILocator _activeLeadsButton;
        private readonly ILocator _newLeadMenuitem;

        // Lead Form Elements
        private readonly ILocator _nameTextBox;
        private readonly ILocator _statusComboBox;
        private readonly ILocator _sectorComboBox;
        private readonly ILocator _regionComboBox;
        private readonly ILocator _numberOfCompetitorsTextBox;

        // Lead Form Dropdown Options
        private readonly ILocator _newStatusOption;
        private readonly ILocator _heatSectorOption;
        private readonly ILocator _ukWideRegionOption;

        // Promotion Elements
        private readonly ILocator _promoteLeadButton;
        private readonly ILocator _numberOfCompetitorsRequiredHeading;
        private readonly ILocator _dialogOkButton;

        // Project Form Elements
        private readonly ILocator _projectNameTextBox;
        private readonly ILocator _projectGovernanceTypeComboBox;
        private readonly ILocator _lcpOption;
        private readonly ILocator _projectComplexityComboBox;
        private readonly ILocator _lowOption;

        // Success Elements
        private readonly ILocator _lcpProjectSavedHeading;

        public LeadPOM(IPage page) : base(page)
        {
            // Leads navigation is a special case: _leadsText for wait, _leadsTreeItem for click
            _leadsText        = page.GetByText("Leads");
            _leadsTreeItem    = page.GetByRole(AriaRole.Treeitem, new() { Name = "Leads" }).Locator("div").Nth(3);
            _activeLeadsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Leads" });
            _newLeadMenuitem  = page.GetByRole(AriaRole.Menuitem, new() { Name = "New Create a new Lead record." });

            _nameTextBox                = page.GetByRole(AriaRole.Textbox,  new() { Name = "Name" });
            _statusComboBox             = page.GetByRole(AriaRole.Combobox, new() { Name = "Status" });
            _sectorComboBox             = page.GetByRole(AriaRole.Combobox, new() { Name = "Sector" });
            _regionComboBox             = page.GetByRole(AriaRole.Combobox, new() { Name = "Region" });
            _numberOfCompetitorsTextBox = page.GetByRole(AriaRole.Textbox,  new() { Name = "Number of Competitors" });

            _newStatusOption    = page.GetByRole(AriaRole.Option, new() { Name = "New" });
            _heatSectorOption   = page.GetByRole(AriaRole.Option, new() { Name = "Heat" });
            _ukWideRegionOption = page.GetByRole(AriaRole.Option, new() { Name = "UK Wide" });

            _promoteLeadButton                  = page.GetByRole(AriaRole.Menuitem, new() { Name = "Promote Lead To Project" });
            _numberOfCompetitorsRequiredHeading = page.GetByRole(AriaRole.Heading,  new() { Name = "Number of Competitors Required" });
            _dialogOkButton                     = page.GetByRole(AriaRole.Button,   new() { Name = "OK" });

            _projectNameTextBox            = page.GetByRole(AriaRole.Textbox,  new() { Name = "Project Name" });
            _projectGovernanceTypeComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Project Governance Type" });
            _lcpOption                     = page.GetByRole(AriaRole.Option,   new() { Name = "LCP", Exact = true });
            _projectComplexityComboBox     = page.GetByRole(AriaRole.Combobox, new() { Name = "Project Complexity" });
            _lowOption                     = page.GetByRole(AriaRole.Option,   new() { Name = "Low" });

            _lcpProjectSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Automation test lead - LCP" });
        }

        public async Task NavigateToLeadForm()
        {
            LoggerHelper.LogInfo("Navigating to lead form...");
            await WaitForElementAsync(_leadsText);
            await ClickElementAsync(_leadsTreeItem);
            await WaitForElementAsync(_activeLeadsButton);
            await ClickElementAsync(_newLeadMenuitem);
            await WaitForElementAsync(_nameTextBox);
            LoggerHelper.LogInfo("Lead form loaded successfully");
        }

        public async Task PopulateLCPLeadAndSave()
        {
            LoggerHelper.LogInfo("Populating LCP lead details...");
            await FillTextFieldAndVerifyAsync(_nameTextBox, "Automation test lead - LCP", "Name");
            await ClickElementAsync(_statusComboBox);
            await ClickElementAsync(_newStatusOption);
            await SelectDropdownOptionAndVerifyAsync(_sectorComboBox, _heatSectorOption, "Heat", "Sector");
            await SelectDropdownOptionAndVerifyAsync(_regionComboBox, _ukWideRegionOption, "UK Wide", "Region");
            await ClickSaveButtonAsync();
            LoggerHelper.LogInfo("LCP lead populated and saved successfully");
        }

        public async Task PromoteLeadAndProvideNumberOfCompetitors()
        {
            LoggerHelper.LogInfo("Promoting lead — expecting Number of Competitors Required dialog...");
            await WaitForElementAsync(_promoteLeadButton);
            await ClickElementAsync(_promoteLeadButton);

            // D365 blocks promotion until Number of Competitors is provided
            await _numberOfCompetitorsRequiredHeading.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            LoggerHelper.LogInfo("Number of Competitors Required dialog displayed — dismissing and filling field");
            await ClickElementAsync(_dialogOkButton);

            await FillTextFieldAndVerifyAsync(_numberOfCompetitorsTextBox, "0", "Number of Competitors");
            await ClickSaveButtonAsync();

            // Promote again — all required fields are now present
            LoggerHelper.LogInfo("Re-promoting lead to project...");
            await WaitForElementAsync(_promoteLeadButton);
            await ClickElementAsync(_promoteLeadButton);
            LoggerHelper.LogInfo("Promote Lead To Project clicked — navigating to project form");
        }

        public async Task SetProjectGovernanceTypeLCPAndSave()
        {
            LoggerHelper.LogInfo("Setting project governance type to LCP...");
            await WaitForElementAsync(_projectNameTextBox);

            await ClickElementAsync(_projectGovernanceTypeComboBox);
            await ClickElementAsync(_lcpOption);

            // Project Complexity is a dependent field that D365 injects after LCP is selected
            await WaitForElementAsync(_projectComplexityComboBox);
            await ClickElementAsync(_projectComplexityComboBox);
            await ClickElementAsync(_lowOption);

            await ClickSaveButtonAsync();
            LoggerHelper.LogInfo("Project governance type set to LCP with Low complexity and saved");
        }

        public async Task ValidateLCPProjectSaved()
        {
            LoggerHelper.LogInfo("Validating LCP project saved successfully...");
            await _lcpProjectSavedHeading.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            string headingText = await _lcpProjectSavedHeading.InnerTextAsync();
            if (!headingText.Contains("Automation test lead - LCP"))
            {
                LoggerHelper.LogError($"LCP project heading mismatch. Actual: {headingText}");
                throw new Exception($"Expected project heading 'Automation test lead - LCP'. Actual: {headingText}");
            }
            LoggerHelper.LogPass("LCP project saved and validated successfully");
        }
    }
}
