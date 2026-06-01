using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class AccountStepDefinitions
    {
        private readonly AccountPOM _accountPOM;

        public AccountStepDefinitions(IPage page)
        {
            _accountPOM = new AccountPOM(page);
        }

        [Given("I am on the Account form")]
        public async Task GivenIAmOnTheAccountForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to Account form...");
                await _accountPOM.NavigateToAccountForm();
                LoggerHelper.LogPass("STEP COMPLETED: Account form loaded successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Account form navigation - {ex.Message}");
                throw;
            }
        }

        [When("I populate all mandatory fields with valid data on the account form")]
        public async Task WhenIPopulateAllMandatoryFieldsWithValidDataOnTheAccountForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating mandatory fields on account form...");
                await _accountPOM.PopulateAllMandatoryFields();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory fields populated successfully on account form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Field population on account form - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button on the account form")]
        public async Task WhenISelectTheSaveButtonOnTheAccountForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving account...");
                await _accountPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully on account form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save operation on account form - {ex.Message}");
                throw;
            }
        }

        [Then("The Account should be saved successfully")]
        public async Task ThenTheAccountShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating account save success...");
                await _accountPOM.ValidateAndCloseForm();
                LoggerHelper.LogPass("STEP COMPLETED: Account saved and form closed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Account save validation - {ex.Message}");
                throw;
            }
        }
    }
}
