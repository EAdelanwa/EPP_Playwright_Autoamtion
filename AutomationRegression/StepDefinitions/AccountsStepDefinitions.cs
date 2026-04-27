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

        [Given("I Navigate to the active Accounts view")]
        public async Task GivenINavigateToTheActiveAccountsView()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to active accounts view...");
                await _accountPOM.NavigateToActiveAccountView();
                LoggerHelper.LogPass("STEP COMPLETED: Active accounts view navigation successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Active accounts view navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I select the new button to create a new Account")]
        public async Task GivenISelectTheNewButtonToCreateANewAccount()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Creating new account...");
                await _accountPOM.ClickNewButton();
                LoggerHelper.LogPass("STEP COMPLETED: New account form opened successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: New account creation - {ex.Message}");
                throw;
            }
        }

        [Given("I am on the Account form")]
        public async Task GivenIAmOnTheAccountForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Accessing account form...");
                await _accountPOM.NavigateToAccountForm();
                LoggerHelper.LogPass("STEP COMPLETED: Account form access successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Account form access - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button without populating any data")]
        public async Task WhenISelectTheSaveButtonWithoutPopulatingAnyData()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Triggering validation by saving empty form...");
                await _accountPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save clicked - validation triggered");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save button click - {ex.Message}");
                throw;
            }
        }

        [Then("I should see validation messages for all mandatory fields on the accounts form")]
        public async Task ThenIShouldSeeValidationMessagesForAllMandatoryFieldsOnTheAccountsForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating mandatory field errors on accounts form...");
                await _accountPOM.ValidateAllMandatoryFieldErrors();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory field validations verified on accounts form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Mandatory field validation on accounts form - {ex.Message}");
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
