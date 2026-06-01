using System;
using Microsoft.Playwright;
using Reqnroll;

namespace AutomationRegression.Drivers
{
    [Binding]
    public class Driver : IDisposable
    {
        private readonly Task<IPage> _page;
        private IBrowser? _browser;
        private IPlaywright? _playwright;
        private bool _disposed = false;

        public Driver()
        {
            bool headless = ResolveHeadless();
            _page = Task.Run(() => InitializePlaywright(headless));
        }

        public IPage Page => _page.Result;

        public void Dispose()
        {
            if (!_disposed)
            {
                _browser?.CloseAsync().GetAwaiter().GetResult();
                _playwright?.Dispose();
                _disposed = true;
            }
        }

        private async Task<IPage> InitializePlaywright(bool headless)
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless
            });

            return await _browser.NewPageAsync();
        }

        // Priority:
        //   1. TF_BUILD set   → ADO pipeline, always headless
        //   2. RUN_HEADLESS set → explicit env var override (avoids conflict with
        //                         Playwright's own PLAYWRIGHT_HEADLESS which the NUnit
        //                         integration intercepts before BrowserTypeLaunchOptions)
        //   3. credentials.json → "headless": true/false — the local toggle
        private static bool ResolveHeadless()
        {
            if (Environment.GetEnvironmentVariable("TF_BUILD") != null)
                return true;

            string? envOverride = Environment.GetEnvironmentVariable("RUN_HEADLESS");
            if (envOverride != null)
                return envOverride.Equals("true", StringComparison.OrdinalIgnoreCase) || envOverride == "1";

            try
            {
                return Credentials.LoadFromProject().Headless;
            }
            catch
            {
                return false;
            }
        }
    }
}
