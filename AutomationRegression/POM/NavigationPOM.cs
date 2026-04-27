using AutomationRegression.POM;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationRegression.POM
{
    public class NavigationPOM : BasePageObjects
    {
        // Top-Level Sitemap Items
        private readonly ILocator _insightsText;
        private readonly ILocator _projectsNavItem;
        private readonly ILocator _leadsNavItem;
        private readonly ILocator _accountsNavItem;
        private readonly ILocator _contactsNavItem;
        private readonly ILocator _portfoliosNavItem;
        private readonly ILocator _campaignsNavItem;
        private readonly ILocator _actionsNavItem;

        // Reports Group — expand toggle + child items
        // .Nth(2) matches the 3rd element with title="Reports" as recorded by codegen
        private readonly ILocator _reportsExpandToggle;
        private readonly ILocator _reportsSitemapGroup;
        private readonly ILocator _idsReportsNavItem;
        private readonly ILocator _projectDirectorsReportNavItem;

        // PMO Group — expand toggle + child items
        // .Nth(2) matches the 3rd element with title="PMO" as recorded by codegen
        private readonly ILocator _pmoExpandToggle;
        private readonly ILocator _pmoSitemapGroup;
        private readonly ILocator _gateDeliverablesNavItem;
        private readonly ILocator _newGateDeliverableNavItem;
        private readonly ILocator _projectDeliverablesNavItem;
        private readonly ILocator _deliverablesNavItem;
        private readonly ILocator _userDashboardsNavItem;

        public NavigationPOM(IPage page) : base(page)
        {
            // Top-level sitemap items
            _insightsText                 = page.GetByText("Insights");
            _projectsNavItem              = page.GetByLabel("Projects", new() { Exact = true });
            _leadsNavItem                 = page.GetByLabel("Leads");
            _accountsNavItem              = page.GetByLabel("Accounts");
            _contactsNavItem              = page.GetByLabel("Contacts");
            _portfoliosNavItem            = page.GetByLabel("Portfolios");
            _campaignsNavItem             = page.GetByLabel("Campaigns");
            _actionsNavItem               = page.GetByLabel("Actions");

            // Reports group
            _reportsExpandToggle          = page.GetByTitle("Reports").Nth(2);
            _reportsSitemapGroup          = page.Locator("#sitemap-entity-Reports");
            _idsReportsNavItem            = page.GetByLabel("IDS Reports");
            _projectDirectorsReportNavItem = page.GetByLabel("Project Directors Report");

            // PMO group
            _pmoExpandToggle              = page.GetByTitle("PMO").Nth(2);
            _pmoSitemapGroup              = page.Locator("#sitemap-entity-PMO");
            _gateDeliverablesNavItem      = page.GetByLabel("Gate Deliverables");
            _newGateDeliverableNavItem    = page.GetByLabel("New Gate Deliverable");
            _projectDeliverablesNavItem   = page.GetByLabel("Project Deliverables");
            _deliverablesNavItem          = page.GetByLabel("Deliverables", new() { Exact = true });
            _userDashboardsNavItem        = page.GetByLabel("User Dashboards");
        }

        // ── Navigation group expansion ────────────────────────────────────────

        public async Task ExpandNavigationGroups()
        {
            LoggerHelper.LogInfo("Expanding Reports and PMO navigation groups...");
            await ClickElementAsync(_reportsExpandToggle);
            await ClickElementAsync(_pmoExpandToggle);
            LoggerHelper.LogInfo("Reports and PMO groups expanded");
        }

        // ── Sitemap validation ────────────────────────────────────────────────

        public async Task ValidateAllSitemapItems()
        {
            LoggerHelper.LogInfo("Validating all sitemap navigation items...");

            var failures = new List<string>();

            // Top-level items
            if (!await IsElementVisibleAsync(_insightsText))
                failures.Add("Insights not visible");

            await CheckNavItemText(_projectsNavItem,              "Projects",                  "Projects",                  failures);
            await CheckNavItemText(_leadsNavItem,                 "Leads",                     "Leads",                     failures);
            await CheckNavItemText(_accountsNavItem,              "Accounts",                  "Accounts",                  failures);
            await CheckNavItemText(_contactsNavItem,              "Contacts",                  "Contacts",                  failures);
            await CheckNavItemText(_portfoliosNavItem,            "Portfolios",                "Portfolios",                failures);
            await CheckNavItemText(_campaignsNavItem,             "Campaigns",                 "Campaigns",                 failures);
            await CheckNavItemText(_actionsNavItem,               "Actions",                   "Actions",                   failures);

            // Reports group and children
            await CheckNavItemText(_reportsSitemapGroup,          "Reports",                   "Reports (group)",           failures);
            await CheckNavItemText(_idsReportsNavItem,            "IDS Reports",               "IDS Reports",               failures);
            await CheckNavItemText(_projectDirectorsReportNavItem,"Project Directors Report",  "Project Directors Report",  failures);

            // PMO group and children
            await CheckNavItemText(_pmoSitemapGroup,              "PMO",                       "PMO (group)",               failures);
            await CheckNavItemText(_gateDeliverablesNavItem,      "Gate Deliverables",         "Gate Deliverables",         failures);
            await CheckNavItemText(_newGateDeliverableNavItem,    "New Gate Deliverable",      "New Gate Deliverable",      failures);
            await CheckNavItemText(_projectDeliverablesNavItem,   "Project Deliverables",      "Project Deliverables",      failures);
            await CheckNavItemText(_deliverablesNavItem,          "Deliverables",              "Deliverables",              failures);
            await CheckNavItemText(_userDashboardsNavItem,        "User Dashboards",           "User Dashboards",           failures);

            if (failures.Any())
            {
                string summary = string.Join(", ", failures);
                LoggerHelper.LogError($"Sitemap validation failed: {summary}");
                throw new Exception($"Sitemap validation failed: {summary}");
            }

            LoggerHelper.LogInfo("PASS All sitemap navigation items validated successfully");
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private async Task CheckNavItemText(
            ILocator locator, string expectedContains, string itemName, List<string> failures)
        {
            try
            {
                string text = await locator.TextContentAsync() ?? string.Empty;
                if (!text.Contains(expectedContains))
                    failures.Add($"{itemName} text mismatch — expected '{expectedContains}', got '{text}'");
            }
            catch (Exception ex)
            {
                failures.Add($"{itemName} not found — {ex.Message}");
            }
        }
    }
}
