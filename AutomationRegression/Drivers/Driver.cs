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
        private bool _disposed = false;

        public Driver() => _page = Task.Run(InitializePlaywright);

        public IPage Page => _page.Result;

        public void Dispose()
        {
            if (!_disposed)
            {
                _browser?.CloseAsync().GetAwaiter().GetResult();
                _disposed = true;
            }
        }

        private async Task<IPage> InitializePlaywright()
        {
            var playwright = await Playwright.CreateAsync();
            bool headless = Environment.GetEnvironmentVariable("PLAYWRIGHT_HEADLESS") == "true";
            _browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless
            });

            return await _browser.NewPageAsync();
        }
    }
}
