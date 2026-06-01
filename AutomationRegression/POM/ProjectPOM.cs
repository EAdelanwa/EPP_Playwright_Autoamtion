using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class ProjectPOM : BasePageObjects
    {
        // Navigation and Menu Elements
        private readonly ILocator _projectsText;
        private readonly ILocator _projectsTreeItem;
        private readonly ILocator _activeProjectsButton;

        // Search / Filter Elements
        private readonly ILocator _projectFilterKeyword;
        private readonly ILocator _automationTestLCPLink;

        // Project Record Field Validation Elements
        private readonly ILocator _projectNameTextBox;
        private readonly ILocator _projectGovernanceTypeComboBox;
        private readonly ILocator _projectComplexityComboBox;
        private readonly ILocator _regionComboBox;
        private readonly ILocator _mouFrameworkComboBox;
        private readonly ILocator _jointVentureSwitch;
        private readonly ILocator _thermalCooperationSwitch;

        // PMO Tab and Financial Approvals Navigation
        private readonly ILocator _pmoTab;
        private readonly ILocator _financialApprovalsHeading;
        private readonly ILocator _addNewFinancialApprovalButton;
        private readonly ILocator _newFinancialApprovalHeading;

        // Popups / Banners
        private readonly ILocator _aiPopupGotItButton;

        // Financial Approval Form Elements
        private readonly ILocator _meetingTypeComboBox;
        private readonly ILocator _gateReviewOption;
        private readonly ILocator _dateOfMeetingComboBox;
        private readonly ILocator _gateNumberComboBox;
        private readonly ILocator _gate0Option;
        private readonly ILocator _approverTextBox;
        private readonly ILocator _analystComboBox;
        private readonly ILocator _analystLookupResult;
        private readonly ILocator _approvedInternalDevExTextBox;
        private readonly ILocator _approvedInternalDevExValidation;
        private readonly ILocator _approvedCapExTextBox;
        private readonly ILocator _approvedExternalDevExTextBox;

        // Success Elements
        private readonly ILocator _projectDetailsTab;

        public ProjectPOM(IPage page) : base(page)
        {
            // Projects navigation uses the same two-locator pattern as Leads
            _projectsText         = page.GetByText("Projects", new() { Exact = true });
            _projectsTreeItem     = page.GetByRole(AriaRole.Treeitem, new() { Name = "Projects" }).Locator("div").Nth(3);
            _activeProjectsButton = page.GetByRole(AriaRole.Button, new() { Name = "Active Projects" });

            _projectFilterKeyword  = page.GetByPlaceholder("Filter by keyword");
            _automationTestLCPLink = page.GetByRole(AriaRole.Link, new() { Name = "Automation test lead - LCP" });

            _projectNameTextBox            = page.GetByRole(AriaRole.Textbox,  new() { Name = "Project Name" });
            _projectGovernanceTypeComboBox = page.GetByRole(AriaRole.Combobox, new() { Name = "Project Governance Type" });
            _projectComplexityComboBox     = page.GetByRole(AriaRole.Combobox, new() { Name = "Project Complexity" });
            _regionComboBox                = page.GetByRole(AriaRole.Combobox, new() { Name = "Region" });
            _mouFrameworkComboBox          = page.GetByRole(AriaRole.Combobox, new() { Name = "MOU/Framework" });
            _jointVentureSwitch            = page.GetByRole(AriaRole.Switch,   new() { Name = "Joint Venture: No" });
            _thermalCooperationSwitch      = page.GetByRole(AriaRole.Switch,   new() { Name = "Thermal Cooperation: No" });

            _pmoTab                        = page.GetByRole(AriaRole.Tab,      new() { Name = "PMO" });
            _financialApprovalsHeading     = page.GetByRole(AriaRole.Heading,  new() { Name = "Financial Approvals" });
            _addNewFinancialApprovalButton = page.GetByRole(AriaRole.Menuitem, new() { Name = "Add New Financial Approval" });
            _newFinancialApprovalHeading   = page.GetByRole(AriaRole.Heading,  new() { Name = "New Financial Approval" });

            _aiPopupGotItButton            = page.GetByText("Got it", new() { Exact = true });

            _meetingTypeComboBox           = page.GetByRole(AriaRole.Combobox, new() { Name = "Meeting Type" });
            _gateReviewOption              = page.GetByRole(AriaRole.Option,   new() { Name = "Gate review" });
            // Date of Meeting — Fluent UI DatePicker: target input directly via placeholder; role changes when calendar opens
            _dateOfMeetingComboBox         = page.GetByPlaceholder("M/d/yyyy");
            _gateNumberComboBox            = page.GetByRole(AriaRole.Combobox, new() { Name = "Gate Number" });
            _gate0Option                   = page.GetByRole(AriaRole.Option,   new() { Name = "Gate 0" });
            _approverTextBox               = page.GetByRole(AriaRole.Textbox,  new() { Name = "Approver" });
            _analystComboBox     = page.GetByRole(AriaRole.Combobox, new() { Name = "Analyst, Lookup" });
            // Inline lookup: type email → option shows email as its ARIA name → click it
            _analystLookupResult = page.GetByRole(AriaRole.Option,   new() { Name = "Ebenezer.Adelanwa@sse.com" });
            _approvedInternalDevExTextBox      = page.GetByRole(AriaRole.Textbox, new() { Name = "Approved Internal DevEx" });
            _approvedInternalDevExValidation   = page.GetByText("Approved Internal DevEx:");
            _approvedCapExTextBox              = page.GetByRole(AriaRole.Textbox, new() { Name = "Approved CapEx" });
            _approvedExternalDevExTextBox      = page.GetByRole(AriaRole.Textbox, new() { Name = "Approved External DevEx" });

            _projectDetailsTab = page.GetByRole(AriaRole.Tab, new() { Name = "Project Details" });
        }

        public async Task NavigateToLCPProjectRecord()
        {
            LoggerHelper.LogInfo("Navigating to LCP project record...");
            await WaitForElementAsync(_projectsText);
            await ClickElementAsync(_projectsTreeItem);
            await WaitForElementAsync(_activeProjectsButton);

            await ClickElementAsync(_projectFilterKeyword);
            await FillINputAsync(_projectFilterKeyword, "*lcp");
            await _projectFilterKeyword.PressAsync("Enter");

            await WaitForElementAsync(_automationTestLCPLink);
            await ClickElementAsync(_automationTestLCPLink);
            await WaitForElementAsync(_projectNameTextBox);
            LoggerHelper.LogInfo("LCP project record loaded successfully");
        }

        public async Task ValidateLCPProjectFields()
        {
            LoggerHelper.LogInfo("Validating LCP project required fields...");

            var failures = new List<string>();

            if (!await IsElementVisibleAsync(_projectNameTextBox))            failures.Add("Project Name");
            if (!await IsElementVisibleAsync(_projectGovernanceTypeComboBox)) failures.Add("Project Governance Type");
            if (!await IsElementVisibleAsync(_projectComplexityComboBox))     failures.Add("Project Complexity");
            if (!await IsElementVisibleAsync(_regionComboBox))                failures.Add("Region");
            if (!await IsElementVisibleAsync(_mouFrameworkComboBox))          failures.Add("MOU/Framework");
            if (!await IsElementVisibleAsync(_jointVentureSwitch))            failures.Add("Joint Venture");
            if (!await IsElementVisibleAsync(_thermalCooperationSwitch))      failures.Add("Thermal Cooperation");

            if (failures.Any())
            {
                string summary = string.Join(", ", failures);
                LoggerHelper.LogError($"LCP project field validation failed — missing: {summary}");
                throw new Exception($"LCP project required fields not visible: {summary}");
            }

            LoggerHelper.LogPass("All LCP project required fields validated successfully");
        }

        public async Task AddFinancialApprovalRecord()
        {
            LoggerHelper.LogInfo("Navigating to PMO tab and opening financial approval form...");
            await ClickElementAsync(_pmoTab);
            await WaitForElementAsync(_financialApprovalsHeading);
            await ClickElementAsync(_addNewFinancialApprovalButton);
            await WaitForElementAsync(_newFinancialApprovalHeading);
            LoggerHelper.LogInfo("New Financial Approval form loaded");

            // Dismiss the 'Fill forms faster with AI' popup — wait for it to appear before checking
            await Task.Delay(2000);
            if (await IsElementVisibleAsync(_aiPopupGotItButton))
            {
                LoggerHelper.LogInfo("Dismissing 'Fill forms faster with AI' popup...");
                await ClickElementAsync(_aiPopupGotItButton);
                await Task.Delay(500);
                LoggerHelper.LogInfo("AI popup dismissed");
            }

            // Meeting Type — explicit wait for Fluent UI Quick Create panel to render options
            LoggerHelper.LogInfo("Selecting Meeting Type: Gate review...");
            await ClickElementAsync(_meetingTypeComboBox);
            await WaitForElementAsync(_gateReviewOption);
            await ClickElementAsync(_gateReviewOption);
            await Task.Delay(500);
            LoggerHelper.LogInfo("Meeting Type set to Gate review");

            // Date of Meeting — Fluent UI DatePicker: click to focus, type date directly, Tab to commit
            string today = DateTime.Today.ToString("M/d/yyyy");
            LoggerHelper.LogInfo($"Filling Date of Meeting with {today}...");
            await ClickElementAsync(_dateOfMeetingComboBox);
            await _dateOfMeetingComboBox.PressSequentiallyAsync(today);
            await _dateOfMeetingComboBox.PressAsync("Tab");
            LoggerHelper.LogInfo("Date of Meeting filled");

            // Gate Number — explicit wait for Fluent UI panel to render options
            LoggerHelper.LogInfo("Selecting Gate Number: Gate 0...");
            await ClickElementAsync(_gateNumberComboBox);
            await WaitForElementAsync(_gate0Option);
            await ClickElementAsync(_gate0Option);
            LoggerHelper.LogInfo("Gate Number set to Gate 0");

            // Approver
            await FillTextFieldAndVerifyAsync(_approverTextBox, "Test", "Approver");

            // Analyst lookup — type first name to trigger D365 user lookup, dismiss popup if it reappears
            LoggerHelper.LogInfo("Selecting Analyst 'Ebenezer Adelanwa'...");
            await ClickElementAsync(_analystComboBox);
            await FillINputAsync(_analystComboBox, "Ebenezer.Adelanwa@sse.com");
            await Task.Delay(2000);
            if (await IsElementVisibleAsync(_aiPopupGotItButton))
            {
                LoggerHelper.LogInfo("Dismissing AI popup before analyst option click...");
                await ClickElementAsync(_aiPopupGotItButton);
                await Task.Delay(500);
            }
            await WaitForElementAsync(_analystLookupResult);
            await ClickElementAsync(_analystLookupResult);
            LoggerHelper.LogInfo("Analyst selected");

            // Initial save to commit core fields
            await ClickSaveButtonAsync();

            // Financial figures — scroll down in case they are below the fold
            await ScrollToBottomAsync();

            // Validate Approved Internal DevEx rejects negative numbers and non-numeric input
            LoggerHelper.LogInfo("Validating Approved Internal DevEx rejects negative value...");
            await FillTextFieldAndVerifyAsync(_approvedInternalDevExTextBox, "-100", "Approved Internal DevEx");
            await ClickSaveButtonAsync();
            await _approvedInternalDevExValidation.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            LoggerHelper.LogInfo("Validation error confirmed for negative value (-100)");

            LoggerHelper.LogInfo("Validating Approved Internal DevEx rejects non-numeric input...");
            await FillTextFieldAndVerifyAsync(_approvedInternalDevExTextBox, "sdfg", "Approved Internal DevEx");
            await ClickSaveButtonAsync();
            await _approvedInternalDevExValidation.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            LoggerHelper.LogInfo("Validation error confirmed for non-numeric input (sdfg)");
            LoggerHelper.LogPass("Approved Internal DevEx field correctly rejects non-positive integers");

            // Fill valid values
            await FillTextFieldAndVerifyAsync(_approvedInternalDevExTextBox, "100000",  "Approved Internal DevEx");
            await ClickSaveButtonAsync();
            await FillTextFieldAndVerifyAsync(_approvedCapExTextBox,          "1000000", "Approved CapEx");
            await FillTextFieldAndVerifyAsync(_approvedExternalDevExTextBox,  "1000000", "Approved External DevEx");
            await ClickSaveButtonAsync();

            LoggerHelper.LogInfo("Financial approval record populated and saved");
        }

        public async Task ValidateFinancialApprovalSaved()
        {
            LoggerHelper.LogInfo("Closing financial approval record and validating project record is in view...");
            await ClickSaveAndCloseButtonAsync();
            await WaitForElementAsync(_projectDetailsTab);
            LoggerHelper.LogPass("Financial approval saved — project record is back in view");
        }
    }
}
