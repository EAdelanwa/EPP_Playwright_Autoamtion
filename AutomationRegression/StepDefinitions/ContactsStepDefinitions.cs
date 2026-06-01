using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class ContactStepDefinitions
    {
        private readonly ContactPOM _contactPOM;

        public ContactStepDefinitions(IPage page)
        {
            _contactPOM = new ContactPOM(page);
        }

        [Given("I am on the contact form")]
        public async Task GivenIAmOnTheContactForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Accessing contact form...");
                await _contactPOM.NavigateToContactForm();
                LoggerHelper.LogPass("STEP COMPLETED: Contact form access successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Contact form access - {ex.Message}");
                throw;
            }
        }

        [When("I populate all mandatory fields with valid data on the contact form")]
        public async Task WhenIPopulateAllMandatoryFieldsWithValidDataOnTheContactForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating mandatory fields on contact form...");
                await _contactPOM.PopulateAllMandatoryFields();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory fields populated successfully on contact form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Field population on contact form - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button on the contact form")]
        public async Task WhenISelectTheSaveButtonOnTheContactForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving contact...");
                await _contactPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully on contact form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save operation on contact form - {ex.Message}");
                throw;
            }
        }

        [Then("The Contact should be saved successfully")]
        public async Task ThenTheContactShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating contact save success...");
                await _contactPOM.ValidateAndCloseForm();
                LoggerHelper.LogPass("STEP COMPLETED: Contact saved and form closed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Contact save validation - {ex.Message}");
                throw;
            }
        }
    }
}
