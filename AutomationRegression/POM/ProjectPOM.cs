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
        private readonly ILocator _projectsLabel;
        private readonly ILocator _projectsText;
        private readonly ILocator _newButtonLabel;

        // Search Elements
        private readonly ILocator _projectFilterSearchBox;
        private readonly ILocator _projectSearchInput;
        private readonly ILocator _leadToProjectLink;

        // Form Elements
        private readonly ILocator _projectDetailsTab;
        private readonly ILocator _numberOfCompetitorsTextBox;

        // Success Elements
        private readonly ILocator _projectSavedHeading;

        public ProjectPOM(IPage page) : base(page)
        {
            // Navigation and Menu locators
            _projectsLabel = page.GetByLabel("Projects", new() { Exact = true });
            _projectsText  = page.GetByText("Projects",  new() { Exact = true });
            _newButtonLabel = page.GetByLabel("New", new() { Exact = true });

            // Search locators
            _projectFilterSearchBox = page.GetByRole(AriaRole.Searchbox, new() { Name = "Project Filter by keyword" });
            _projectSearchInput     = page.GetByRole(AriaRole.Searchbox, new() { Name = "Apply begins with filter on" });
            _leadToProjectLink      = page.GetByRole(AriaRole.Link, new() { Name = "Lead to Project automation" });

            // Form locators
            _projectDetailsTab          = page.GetByRole(AriaRole.Tab, new() { Name = "Project Details" });
            _numberOfCompetitorsTextBox = page.Locator("//input[@aria-label='Number of Competitors']")
                .Or(page.Locator("[data-id='deit_numberofcompetitors.fieldControl-whole-number-text-input']"))
                .Or(page.GetByRole(AriaRole.Textbox, new() { Name = "Number of Competitors" }));

            // Success locators
            _projectSavedHeading = page.GetByRole(AriaRole.Heading, new() { Name = "Lead to Project automation test" });
        }

        public async Task NavigateToActiveProjectView()
        {
            LoggerHelper.LogInfo("Navigating to active Projects view...");
            await _projectsLabel.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Projects nav item is visible");
            await ClickElementAsync(_projectsText);
            await _newButtonLabel.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("Active Projects view loaded — New button is visible");
        }

        public async Task OpenExistingProjectRecord()
        {
            LoggerHelper.LogInfo("Searching for existing project record 'Lead to Project automation test'...");
            await _projectFilterSearchBox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Project filter search box is visible");
            await ClickElementAsync(_projectFilterSearchBox);
            await _projectSearchInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Search input is visible");
            await _projectSearchInput.FillAsync("Lead to Project automation test");
            await _projectSearchInput.PressAsync("Enter");
            await _leadToProjectLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Project record link is visible in search results");
            await ClickElementAsync(_leadToProjectLink);
            LoggerHelper.LogInfo("Waiting 25 seconds for project form to fully render...");
            await Task.Delay(25000);
            LoggerHelper.LogInfo("Project record opened and form render wait complete");
        }

        public async Task PopulateRequiredFieldsOnProjectRecord()
        {
            LoggerHelper.LogInfo("Populating required fields on the project record...");
            await ScrollToBottomAsync();
            await _numberOfCompetitorsTextBox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Number of Competitors field is visible");
            await FillTextFieldAndVerifyAsync(_numberOfCompetitorsTextBox, "0", "Number of Competitors");
            LoggerHelper.LogInfo("Required fields on project record populated successfully");
        }

        public async Task ClickSaveButton()
        {
            await ClickSaveButtonAsync();
        }

        public async Task ValidateProjectSavedSuccessfully()
        {
            LoggerHelper.LogInfo("Validating project saved successfully...");
            await Task.Delay(2000);
            await _projectSavedHeading.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Project heading 'Lead to Project automation test' is visible");
            await _projectDetailsTab.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Project Details tab is visible");
            await SaveButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 60000 });
            LoggerHelper.LogInfo("PASS Save button is visible — form is in saved state");
            LoggerHelper.LogPass("Project saved and validated successfully");
        }
    }
}
