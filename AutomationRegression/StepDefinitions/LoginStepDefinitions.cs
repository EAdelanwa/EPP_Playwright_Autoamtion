using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private readonly LoginPOM _loginPOM;
        private readonly Credentials _credentials;

        public LoginStepDefinitions(IPage page)
        {
            _loginPOM = new LoginPOM(page);
            _credentials = Credentials.LoadFromProject();

            LoggerHelper.LogInfo($"Credentials loaded - Email: {_credentials.Email}");
        }

        [Given("I navigate to the EPP app")]
        public async Task GivenINavigateToTheEPPApp()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Navigating to the EPP app...");
                await _loginPOM.NavigateToEnvironment();
                LoggerHelper.LogPass("STEP COMPLETED: Successfully navigated to the EPP app");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: EPP app navigation - {ex.Message}");
                throw;
            }
        }

        [Given("I login with my valid credentials")]
        public async Task GivenILoginWithMyValidCredentials()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Logging in with valid credentials...");
                await _loginPOM.EnterEmailAddress(_credentials.Email);
                await _loginPOM.ClickNextButton();
                await _loginPOM.EnterPassword(_credentials.Password);
                await _loginPOM.ClickSignInButton();
                await _loginPOM.ClickYesButton();
                await _loginPOM.ClickEPPAppTileAsync();
                await _loginPOM.DismissSensitivityLabelAsync();
                await _loginPOM.SetBrowserZoomAsync();
                LoggerHelper.LogPass("STEP COMPLETED: Successfully logged in");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Login - {ex.Message}");
                LoggerHelper.LogError($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        [Then("I am logged in successfully")]
        public async Task ThenIAmLoggedInSuccessfully()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Verifying EPP app is visible after login...");
                await _loginPOM.IsEPPAppVisible();
                LoggerHelper.LogPass("STEP COMPLETED: EPP app is visible - login confirmed");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Login verification - {ex.Message}");
                throw;
            }
        }
    }
}
