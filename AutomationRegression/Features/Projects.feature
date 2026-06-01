Feature: Projects

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@ValidateProject-LCPFields
Scenario: Validate required fields on the LCP project record
    Given I navigate to the LCP project record
    Then The LCP project required fields should be present

@AddFinancialApproval-LCPProject
Scenario: Add a financial approval record to the LCP project
    Given I navigate to the LCP project record
    When I add a financial approval record
    Then The financial approval should be saved successfully
