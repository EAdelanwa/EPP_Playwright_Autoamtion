using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class CampaignStepDefinitions
    {
        private readonly CampaignPOM _campaignPOM;

        public CampaignStepDefinitions(IPage page)
        {
            _campaignPOM = new CampaignPOM(page);
        }

        [Given("I Navigate to the active campaign view")]
        public async Task GivenINavigateToTheActiveCampaignView()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to active campaign view...");
                await _campaignPOM.NavigateToActiveCampaignView();
                LoggerHelper.LogPass("STEP COMPLETED: Active campaign view navigation successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Active campaign view navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I select the new button to create a new campaign")]
        public async Task GivenISelectTheNewButtonToCreateANewCampaign()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Creating new campaign...");
                await _campaignPOM.ClickNewButton();
                LoggerHelper.LogPass("STEP COMPLETED: New campaign form opened successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: New campaign creation - {ex.Message}");
                throw;
            }
        }

        [Given("I am on the campaign form")]
        public async Task GivenIAmOnTheCampaignForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Accessing campaign form...");
                await _campaignPOM.NavigateToCampaignForm();
                LoggerHelper.LogPass("STEP COMPLETED: Campaign form access successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Campaign form access - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button without entering any data on the campaign form")]
        public async Task WhenISelectTheSaveButtonWithoutEnteringAnyDataOnTheCampaignForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Triggering validation by saving empty campaign form...");
                await _campaignPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save clicked - validation triggered");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save button click - {ex.Message}");
                throw;
            }
        }

        [Then("I should see validation messages for all mandatory fields on the campaign form")]
        public async Task ThenIShouldSeeValidationMessagesForAllMandatoryFieldsOnTheCampaignForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating mandatory field errors on campaign form...");
                await _campaignPOM.ValidateAllMandatoryFieldErrors();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory field validations verified on campaign form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Mandatory field validation on campaign form - {ex.Message}");
                throw;
            }
        }

        [When("I populate all mandatory fields with valid data on the campaign form")]
        public async Task WhenIPopulateAllMandatoryFieldsWithValidDataOnTheCampaignForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating mandatory fields on campaign form...");
                await _campaignPOM.PopulateAllMandatoryFields();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory fields populated successfully on campaign form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Field population on campaign form - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button on the campaign form")]
        public async Task WhenISelectTheSaveButtonOnTheCampaignForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving campaign...");
                await _campaignPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully on campaign form");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save operation on campaign form - {ex.Message}");
                throw;
            }
        }

        [Then("The campaign should be saved successfully")]
        public async Task ThenTheCampaignShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating campaign save success...");
                await _campaignPOM.ValidateAndCloseForm();
                LoggerHelper.LogPass("STEP COMPLETED: Campaign saved and form closed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Campaign save validation - {ex.Message}");
                throw;
            }
        }
    }
}
