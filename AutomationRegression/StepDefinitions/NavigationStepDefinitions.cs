using System;
using AutomationRegression.POM;
using Reqnroll;
using Microsoft.Playwright;

namespace AutomationRegression.StepDefinitions
{
    [Binding]
    public class NavigationStepDefinitions
    {
        private readonly NavigationPOM _navigationPOM;

        public NavigationStepDefinitions(IPage page)
        {
            _navigationPOM = new NavigationPOM(page);
        }

        [When("I expand the Reports and PMO navigation groups")]
        public async Task WhenIExpandTheReportsAndPMONavigationGroups()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Expanding Reports and PMO navigation groups...");
                await _navigationPOM.ExpandNavigationGroups();
                LoggerHelper.LogPass("STEP COMPLETED: Reports and PMO navigation groups expanded successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Navigation group expansion - {ex.Message}");
                throw;
            }
        }

        [Then("all sitemap navigation items should be visible")]
        public async Task ThenAllSitemapNavigationItemsShouldBeVisible()
        {
            try
            {
                LoggerHelper.LogInfo("STEP: Validating all sitemap navigation items...");
                await _navigationPOM.ValidateAllSitemapItems();
                LoggerHelper.LogPass("STEP COMPLETED: All sitemap navigation items validated successfully");
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError($"STEP FAILED: Sitemap navigation validation - {ex.Message}");
                throw;
            }
        }
    }
}
