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

        [Given("I Navigate to the active lead view")]
        public async Task GivenINavigateToTheActiveLeadView()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to active lead view...");
                await _leadPOM.NavigateToActiveLeadView();
                LoggerHelper.LogPass("STEP COMPLETED: Active lead view navigation successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Active lead view navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I select the new button to create a new Lead")]
        public async Task GivenISelectTheNewButtonToCreateANewLead()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Creating new lead...");
                await _leadPOM.ClickNewButton();
                LoggerHelper.LogPass("STEP COMPLETED: New lead form opened successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: New lead creation - {ex.Message}");
                throw;
            }
        }

        [Given("I am on the lead form")]
        public async Task GivenIAmOnTheLeadForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Accessing lead form...");
                await _leadPOM.NavigateToLeadForm();
                LoggerHelper.LogPass("STEP COMPLETED: Lead form access successful");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lead form access - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button without entering any data")]
        public async Task WhenISelectTheSaveButtonWithoutEnteringAnyData()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Triggering validation by saving empty form...");
                await _leadPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save clicked - validation triggered");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save button click - {ex.Message}");
                throw;
            }
        }

        [Then("I should see validation messages for all mandatory fields")]
        public async Task ThenIShouldSeeValidationMessagesForAllMandatoryFields()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating mandatory field errors...");
                await _leadPOM.ValidateAllMandatoryFieldErrors();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory field validations verified");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Mandatory field validation - {ex.Message}");
                throw;
            }
        }

        [When("I populate all mandatory fields with valid data")]
        public async Task WhenIPopulateAllMandatoryFieldsWithValidData()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Populating mandatory fields...");
                await _leadPOM.PopulateAllMandatoryFields();
                LoggerHelper.LogPass("STEP COMPLETED: All mandatory fields populated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Field population - {ex.Message}");
                throw;
            }
        }

        [When("I select the save button")]
        public async Task WhenISelectTheSaveButton()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving lead...");
                await _leadPOM.ClickSaveButton();
                LoggerHelper.LogPass("STEP COMPLETED: Save button clicked successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save operation - {ex.Message}");
                throw;
            }
        }

        [Then("The lead should be saved successfully")]
        public async Task ThenTheLeadShouldBeSavedSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating lead save success...");
                await _leadPOM.ValidateAndCloseForm();
                LoggerHelper.LogPass("STEP COMPLETED: Lead saved and form closed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lead save validation - {ex.Message}");
                throw;
            }
        }

        [When("I fill in the lead name for the promotion test")]
        public async Task WhenIFillInTheLeadNameForThePromotionTest()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Filling lead name for promotion test...");
                await _leadPOM.FillNameField("Lead to Project automation test");
                LoggerHelper.LogPass("STEP COMPLETED: Lead name filled successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Fill lead name - {ex.Message}");
                throw;
            }
        }

        [When("I select Heat as the lead sector")]
        public async Task WhenISelectHeatAsTheLeadSector()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Selecting Heat as lead sector...");
                await _leadPOM.SelectSectorHeat();
                LoggerHelper.LogPass("STEP COMPLETED: Heat sector selected successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Select Heat sector - {ex.Message}");
                throw;
            }
        }

        [When("I select UK Wide as the lead region")]
        public async Task WhenISelectUKWideAsTheLeadRegion()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Selecting UK Wide as lead region...");
                await _leadPOM.SelectRegionUKWide();
                LoggerHelper.LogPass("STEP COMPLETED: UK Wide region selected successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Select UK Wide region - {ex.Message}");
                throw;
            }
        }

        [When("I select Lost as the lead status")]
        public async Task WhenISelectLostAsTheLeadStatus()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Selecting Lost as lead status...");
                await _leadPOM.SelectStatusLost();
                LoggerHelper.LogPass("STEP COMPLETED: Lost status selected successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Select Lost status - {ex.Message}");
                throw;
            }
        }

        [When("I select New as the lead status")]
        public async Task WhenISelectNewAsTheLeadStatus()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Selecting New as lead status...");
                await _leadPOM.SelectStatusNew();
                LoggerHelper.LogPass("STEP COMPLETED: New status selected successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Select New status - {ex.Message}");
                throw;
            }
        }

        [Then("I should see a lost status confirmation dialog")]
        public async Task ThenIShouldSeeALostStatusConfirmationDialog()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating lost status confirmation dialog...");
                await _leadPOM.ValidateLostStatusConfirmationDialog();
                LoggerHelper.LogPass("STEP COMPLETED: Lost status confirmation dialog validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lost status dialog validation - {ex.Message}");
                throw;
            }
        }

        [When("I confirm the lost status dialog")]
        public async Task WhenIConfirmTheLostStatusDialog()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Confirming lost status dialog...");
                await _leadPOM.ConfirmLostStatusDialog();
                LoggerHelper.LogPass("STEP COMPLETED: Lost status dialog confirmed successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Confirm lost status dialog - {ex.Message}");
                throw;
            }
        }

        [When("I save the lead for promotion")]
        public async Task WhenISaveTheLeadForPromotion()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Saving lead for promotion...");
                await _leadPOM.SaveLeadForPromotion();
                LoggerHelper.LogPass("STEP COMPLETED: Lead saved and ready for promotion");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Save lead for promotion - {ex.Message}");
                throw;
            }
        }

        [When("I promote the lead to a project")]
        public async Task WhenIPromoteTheLeadToAProject()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Promoting lead to a project...");
                await _leadPOM.ClickPromoteLeadToProject();
                LoggerHelper.LogPass("STEP COMPLETED: Promote Lead To Project clicked successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Promote lead to project - {ex.Message}");
                throw;
            }
        }

        [Then("I should see that the lead cannot be promoted due to lost status")]
        public async Task ThenIShouldSeeThatTheLeadCannotBePromotedDueToLostStatus()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating lead cannot be promoted due to lost status...");
                await _leadPOM.ValidateCannotPromoteLostLead();
                LoggerHelper.LogPass("STEP COMPLETED: Conversion failed dialog and banner validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Cannot promote lost lead validation - {ex.Message}");
                throw;
            }
        }

        [Then("I should see the MVA Likelihood to Convert and Status fields on the lead form")]
        public async Task ThenIShouldSeeTheMVALikelihoodToConvertAndStatusFieldsOnTheLeadForm()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating MVA, Likelihood To Convert, and Status fields are present...");
                await _leadPOM.ValidateAdditionalFieldsPresent();
                LoggerHelper.LogPass("STEP COMPLETED: MVA, Likelihood To Convert, and Status fields validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Additional field validation - {ex.Message}");
                throw;
            }
        }

        [Then("I should see the lead was promoted to a project successfully")]
        public async Task ThenIShouldSeeTheLeadWasPromotedToAProjectSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating lead was promoted to a project successfully...");
                await _leadPOM.ValidateLeadPromotedToProject();
                LoggerHelper.LogPass("STEP COMPLETED: Lead promoted dialog, banner, and project link validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Lead promotion validation - {ex.Message}");
                throw;
            }
        }
    }
}
