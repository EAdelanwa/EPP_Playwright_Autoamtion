using AutomationRegression.POM;
using AutomationRegression;
using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class LoginPOM : BasePageObjects
    {
        private IPage _page;

        // Navigation and Menu Elements (Microsoft login flow)
        private readonly ILocator _emailAddressField;
        private readonly ILocator _nextButton;
        private readonly ILocator _passwordField;
        private readonly ILocator _signinButton;
        private readonly ILocator _yesButton;

        // App Landing Page
        private readonly ILocator _eppAppTile;
        private readonly string _appsLandingPageUrl;

        // Post-Login Elements
        private readonly ILocator _sensitivityLabelClose;
        private readonly ILocator _eppAppHeader;

        public LoginPOM(IPage page) : base(page)
        {
            _page = page;

            _emailAddressField = page.GetByRole(AriaRole.Textbox, new() { Name = "Enter your email, phone, or" });

            // The Microsoft login flow reuses the same button element for both the "Next"
            // step (after email) and the "Sign in" step (after password). Both locators
            // resolve to distinct visible buttons at their respective points in the flow.
            _nextButton    = page.GetByRole(AriaRole.Button, new() { Name = "Next" });
            _passwordField = page.Locator("input[type='password']");
            _signinButton  = page.GetByRole(AriaRole.Button, new() { Name = "Sign in" });
            _yesButton     = page.GetByRole(AriaRole.Button, new() { Name = "Yes" });

            // data-type selector per framework rules — GetByRole(Link) does not match D365 app tiles
            _eppAppTile = page.Locator("iframe[title='AppLandingPage']")
                              .ContentFrame
                              .Locator("div[data-type='app-title'][title='Enterprise Project Portal']");

            // Information protection / sensitivity label banner — dismissed via its Close button.
            // localizetooltip='Close' is specific to this D365 component; title='Close' alone is too generic.
            _sensitivityLabelClose = page.Locator("button[localizetooltip='Close']");

            // ARIA role button (breadcrumb nav button shown after EPP loads) — preferred over XPath
            _eppAppHeader = page.GetByRole(AriaRole.Button, new() { Name = "Enterprise Project Portal" });

            _appsLandingPageUrl = Credentials.LoadFromProject().AppUrl + "/main.aspx?forceUCI=1&pagetype=apps";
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
                // 20s to allow the OAuth redirect from Sign In to "Stay signed in?" to complete
                await _yesButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 20000 });
                await ClickElementAsync(_yesButton);
                LoggerHelper.LogInfo("Yes button clicked.");
            }
            catch (TimeoutException)
            {
                LoggerHelper.LogInfo("'Stay signed in?' prompt not displayed — continuing login.");
            }
        }

        public async Task ClickEPPAppTileAsync()
        {
            LoggerHelper.LogInfo("Navigating to apps landing page...");
            await _page.GotoAsync(_appsLandingPageUrl);
            LoggerHelper.LogInfo("Waiting for EPP app tile...");
            await _eppAppTile.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
            await _eppAppTile.ClickAsync();
            LoggerHelper.LogInfo("EPP app tile clicked.");
        }

        public async Task DismissSensitivityLabelAsync()
        {
            LoggerHelper.LogInfo("Checking for sensitivity label banner...");
            try
            {
                await _sensitivityLabelClose.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 8000 });
                await _sensitivityLabelClose.ClickAsync();
                LoggerHelper.LogInfo("Sensitivity label banner dismissed.");
            }
            catch (TimeoutException)
            {
                LoggerHelper.LogInfo("Sensitivity label banner not shown — continuing.");
            }
        }

        public async Task SetBrowserZoomAsync()
        {
            LoggerHelper.LogInfo("Setting browser zoom to 47.5%...");
            await _page.EvaluateAsync("document.documentElement.style.zoom = '0.475'");
            LoggerHelper.LogInfo("Browser zoom set to 47.5%.");
        }

        public async Task IsEPPAppVisible()
        {
            LoggerHelper.LogInfo("Validating EPP app loaded — waiting for Enterprise Project Portal header...");
            try
            {
                await _eppAppHeader.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
                string headerText = await _eppAppHeader.InnerTextAsync();
                if (!headerText.Contains("Enterprise Project Portal"))
                {
                    LoggerHelper.LogError($"EPP header text mismatch. Got: '{headerText}'");
                    throw new Exception($"EPP header text mismatch. Expected 'Enterprise Project Portal', got: '{headerText}'");
                }
                LoggerHelper.LogPass("Enterprise Project Portal header confirmed — login validated.");
            }
            catch (TimeoutException)
            {
                LoggerHelper.LogError("Enterprise Project Portal header not found after 30s.");
                throw new Exception("EPP app did not load — Enterprise Project Portal header not visible.");
            }
        }
    }
}
