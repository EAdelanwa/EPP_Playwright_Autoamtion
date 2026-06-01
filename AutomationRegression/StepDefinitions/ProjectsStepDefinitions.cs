using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class ProjectStepDefinitions
    {
        private readonly ProjectPOM _projectPOM;

        public ProjectStepDefinitions(IPage page)
        {
            _projectPOM = new ProjectPOM(page);
        }

        [Given("I navigate to the LCP project record")]
        public async Task GivenINavigateToTheLCPProjectRecord()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to LCP project record...");
                await _projectPOM.NavigateToLCPProjectRecord();
                LoggerHelper.LogPass("STEP COMPLETED: LCP project record loaded successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: LCP project navigation - {ex.Message}");
                throw;
            }
        }

        [Then("The LCP project required fields should be present")]
        public async Task ThenTheLCPProjectRequiredFieldsShouldBePresent()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating LCP project required fields...");
                await _projectPOM.ValidateLCPProjectFields();
                LoggerHelper.LogPass("STEP COMPLETED: All LCP project required fields validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: LCP project field validation - {ex.Message}");
                throw;
            }
        }

        [When("I add a financial approval record")]
        public async Task WhenIAddAFinancialApprovalRecord()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Adding financial approval record...");
                await _projectPOM.AddFinancialApprovalRecord();
                LoggerHelper.LogPass("STEP COMPLETED: Financial approval record added successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Add financial approval record - {ex.Message}");
                throw;
            }
        }

        [Then("The financial approval should be saved successfully")]
        public async Task ThenTheFinancialApprovalShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating financial approval saved...");
                await _projectPOM.ValidateFinancialApprovalSaved();
                LoggerHelper.LogPass("STEP COMPLETED: Financial approval saved and project record confirmed");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Financial approval save validation - {ex.Message}");
                throw;
            }
        }
    }
}
