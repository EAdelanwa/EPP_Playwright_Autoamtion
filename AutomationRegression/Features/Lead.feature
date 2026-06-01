Feature: Lead

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateLead-LCPProject
Scenario: Create and promote a lead to an LCP project
    Given I am on the lead form
    When I populate the LCP lead details and save
    And I promote the lead and provide number of competitors
    And I set the project governance type to LCP and save
    Then The LCP project should be saved successfully
