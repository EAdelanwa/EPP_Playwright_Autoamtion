using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class PortfolioStepDefinitions
    {
        private readonly PortfolioPOM _portfolioPOM;

        public PortfolioStepDefinitions(IPage page)
        {
            _portfolioPOM = new PortfolioPOM(page);
        }

        [Given("I Navigate to the active Portfolio view")]
        public async Task GivenINavigateToTheActivePortfolioView()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to active portfolio view...");
                await _portfolioPOM.NavigateToActivePortfolioView();
                LoggerHelper.LogPass("STEP COMPLETED: Active portfolio view navigation successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Active portfolio view navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I select the new button to create a new Portfolio")]
        public async Task GivenISelectTheNewButtonToCreateANewPortfolio()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Creating new portfolio form...");
                await _portfolioPOM.ClickNewButton();
                LoggerHelper.LogPass("STEP COMPLETED: New portfolio form opened successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: New portfolio form creation - {ex.Message}");
                throw;
            }
        }

        [Given("I am on the Portfolio form")]
        public async Task GivenIAmOnThePortfolioForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Accessing portfolio form...");
                await _portfolioPOM.NavigateToPortfolioForm();
                LoggerHelper.LogPass("STEP COMPLETED: Portfolio form access successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Portfolio form access - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button without entering any data on the Portfolio form")]
        public async Task WhenISelectTheSaveButtonWithoutEnteringAnyDataOnThePortfolioForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Triggering validation by saving empty portfolio form...");
                await _portfolioPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save clicked - validation triggered");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save button click - {ex.Message}");
                throw;
            }
        }

        [Then("I should see validation messages for all mandatory fields on the Portfolio form")]
        public async Task ThenIShouldSeeValidationMessagesForAllMandatoryFieldsOnThePortfolioForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating mandatory field errors on portfolio form...");
                await _portfolioPOM.ValidateAllMandatoryFieldErrors();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory field validations verified on portfolio form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Mandatory field validation on portfolio form - {ex.Message}");
                throw;
            }
        }

        [When("I populate all mandatory fields with valid data on the Portfolio form")]
        public async Task WhenIPopulateAllMandatoryFieldsWithValidDataOnThePortfolioForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating mandatory fields on portfolio form...");
                await _portfolioPOM.PopulateAllMandatoryFields();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory fields populated successfully on portfolio form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Field population on portfolio form - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button on the Portfolio form")]
        public async Task WhenISelectTheSaveButtonOnThePortfolioForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving portfolio...");
                await _portfolioPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully on portfolio form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save operation on portfolio form - {ex.Message}");
                throw;
            }
        }

        [Then("The Portfolio should be saved successfully")]
        public async Task ThenThePortfolioShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating portfolio save success...");
                await _portfolioPOM.ValidateAndCloseForm();
                LoggerHelper.LogPass("STEP COMPLETED: Portfolio saved and form closed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Portfolio save validation - {ex.Message}");
                throw;
            }
        }
    }
}
