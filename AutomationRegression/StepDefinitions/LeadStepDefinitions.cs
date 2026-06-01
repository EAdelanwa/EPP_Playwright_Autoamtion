using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class LeadStepDefinitions
    {
        private readonly LeadPOM _leadPOM;

        public LeadStepDefinitions(IPage page)
        {
            _leadPOM = new LeadPOM(page);
        }

        [Given("I am on the lead form")]
        public async Task GivenIAmOnTheLeadForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to lead form...");
                await _leadPOM.NavigateToLeadForm();
                LoggerHelper.LogPass("STEP COMPLETED: Lead form loaded successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lead form navigation - {ex.Message}");
                throw;
            }
        }

        [When("I populate the LCP lead details and save")]
        public async Task WhenIPopulateTheLCPLeadDetailsAndSave()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating LCP lead details...");
                await _leadPOM.PopulateLCPLeadAndSave();
                LoggerHelper.LogPass("STEP COMPLETED: LCP lead details populated and saved successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: LCP lead population - {ex.Message}");
                throw;
            }
        }

        [When("I promote the lead and provide number of competitors")]
        public async Task WhenIPromoteTheLeadAndProvideNumberOfCompetitors()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Promoting lead and providing number of competitors...");
                await _leadPOM.PromoteLeadAndProvideNumberOfCompetitors();
                LoggerHelper.LogPass("STEP COMPLETED: Lead promoted to project successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lead promotion - {ex.Message}");
                throw;
            }
        }

        [When("I set the project governance type to LCP and save")]
        public async Task WhenISetTheProjectGovernanceTypeToLCPAndSave()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Setting project governance type to LCP...");
                await _leadPOM.SetProjectGovernanceTypeLCPAndSave();
                LoggerHelper.LogPass("STEP COMPLETED: Project governance type set to LCP and saved");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Set project governance type - {ex.Message}");
                throw;
            }
        }

        [Then("The LCP project should be saved successfully")]
        public async Task ThenTheLCPProjectShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating LCP project saved...");
                await _leadPOM.ValidateLCPProjectSaved();
                LoggerHelper.LogPass("STEP COMPLETED: LCP project validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: LCP project validation - {ex.Message}");
                throw;
            }
        }
    }
}
