Feature: Navigation

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@ValidateNavigation-SitemapItems
Scenario: Validate sitemap navigation items are visible after login
    When I expand the Reports and PMO navigation groups
    Then all sitemap navigation items should be visible
