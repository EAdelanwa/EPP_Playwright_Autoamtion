Feature: Projects

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@NavigateProject-ExistingRecord
Scenario: Navigate to the project record
    Given I navigate to the active Projects view
    When I search for and open the existing project record
    And I populate the required fields on the project record
    And I select the save button on the project form
    Then The project should be saved successfully
