Feature: Portfolio

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreatePortfolio-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create Portfolio
    Given I Navigate to the active Portfolio view
    And I select the new button to create a new Portfolio
    When I select the save button without entering any data on the Portfolio form
    Then I should see validation messages for all mandatory fields on the Portfolio form

@CreatePortfolio-SuccessfullySave
Scenario: Successfully save a Portfolio
    Given I am on the Portfolio form
    When I populate all mandatory fields with valid data on the Portfolio form
    And I select the save button on the Portfolio form
    Then The Portfolio should be saved successfully
