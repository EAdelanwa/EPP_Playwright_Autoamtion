using AutomationRegression.POM;
using AutomationRegression;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class LoginPOM : BasePageObjects
    {
        private IPage _page;
        private readonly ILocator _emailAddressField;
        private readonly ILocator _nextButton;
        private readonly ILocator _passwordField;
        private readonly ILocator _signinButton;
        private readonly ILocator _yesButton;
        private readonly ILocator _eppAppHeader;


        public LoginPOM(IPage page) : base(page)
        {
            _page = page;
            _emailAddressField = page.Locator("//input[@id='i0116']");

            // The Microsoft login flow reuses the same button element (id='idSIButton9') for
            // both the "Next" step (after entering email) and the "Sign in" step (after entering
            // password). Both locators intentionally point to the same XPath.
            _nextButton = page.Locator("//input[@id='idSIButton9']");
            _passwordField = page.Locator("//input[@id='i0118']");
            _signinButton = page.Locator("//input[@id='idSIButton9']");

            _yesButton = page.Locator("//input[@data-report-event='Signin_Submit' and @value='Yes']");
            _eppAppHeader = page.Locator("//span[@data-id='appBreadCrumbText' and text()='Enterprise Project Portal']");
        }

        public async Task NavigateToEnvironment()
        {
            await NavigateToEPPApp();
        }

        public async Task EnterEmailAddress(string emailAddress)
        {
            LoggerHelper.LogInfo($"Entering email address: {emailAddress}");
            await FillINputAsync(_emailAddressField, emailAddress);
            LoggerHelper.LogInfo("Email address entered successfully.");
        }

        public async Task ClickNextButton()
        {
            LoggerHelper.LogInfo("Clicking Next button...");
            await ClickElementAsync(_nextButton);
            LoggerHelper.LogInfo("Next button clicked.");
        }

        public async Task EnterPassword(string password)
        {
            LoggerHelper.LogInfo("Entering password...");
            await FillINputAsync(_passwordField, password);
            LoggerHelper.LogInfo("Password entered successfully.");
        }

        public async Task ClickSignInButton()
        {
            LoggerHelper.LogInfo("Clicking Sign In button...");
            await ClickElementAsync(_signinButton);
            LoggerHelper.LogInfo("Sign In button clicked.");
        }

        public async Task ClickYesButton()
        {
            LoggerHelper.LogInfo("Checking for 'Stay signed in?' prompt...");
            try
            {
                await _yesButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
                await ClickElementAsync(_yesButton);
                LoggerHelper.LogInfo("Yes button clicked.");
            }
            catch (TimeoutException)
            {
                LoggerHelper.LogInfo("'Stay signed in?' prompt not displayed — continuing login.");
            }
        }

        public async Task IsEPPAppVisible()
        {
            LoggerHelper.LogInfo("Checking if the EPP app is visible...");
            bool isVisible = await IsElementVisibleAsync(_eppAppHeader);
            await Task.Delay(5000);
            if (isVisible)
            {
                LoggerHelper.LogInfo("EPP app is visible.");
            }
            else
            {
                LoggerHelper.LogError("EPP app is not visible.");
                throw new Exception("EPP app is not visible.");
            }
        }



    }
}
