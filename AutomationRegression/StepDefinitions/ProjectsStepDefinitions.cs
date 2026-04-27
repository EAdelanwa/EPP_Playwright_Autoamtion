using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class ProjectsStepDefinitions
    {
        private readonly ProjectPOM _projectPOM;

        public ProjectsStepDefinitions(IPage page)
        {
            _projectPOM = new ProjectPOM(page);
        }

        [Given("I navigate to the active Projects view")]
        public async Task GivenINavigateToTheActiveProjectsView()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to active Projects view...");
                await _projectPOM.NavigateToActiveProjectView();
                LoggerHelper.LogPass("STEP COMPLETED: Active Projects view navigation successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Active Projects view navigation - {ex.Message}");
                throw;
            }
        }

        [When("I search for and open the existing project record")]
        public async Task WhenISearchForAndOpenTheExistingProjectRecord()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Searching for and opening existing project record...");
                await _projectPOM.OpenExistingProjectRecord();
                LoggerHelper.LogPass("STEP COMPLETED: Existing project record opened successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Open existing project record - {ex.Message}");
                throw;
            }
        }

        [When("I populate the required fields on the project record")]
        public async Task WhenIPopulateTheRequiredFieldsOnTheProjectRecord()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating required fields on the project record...");
                await _projectPOM.PopulateRequiredFieldsOnProjectRecord();
                LoggerHelper.LogPass("STEP COMPLETED: Required project fields populated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Populate required project fields - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button on the project form")]
        public async Task WhenISelectTheSaveButtonOnTheProjectForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving project...");
                await _projectPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save project - {ex.Message}");
                throw;
            }
        }

        [Then("The project should be saved successfully")]
        public async Task ThenTheProjectShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating project save success...");
                await _projectPOM.ValidateProjectSavedSuccessfully();
                LoggerHelper.LogPass("STEP COMPLETED: Project saved and validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Project save validation - {ex.Message}");
                throw;
            }
        }
    }
}
