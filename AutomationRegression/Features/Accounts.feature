Feature: Accounts

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateAccount-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create Accounts
    Given I Navigate to the active Accounts view
    And I select the new button to create a new Account
    When I select the save button without populating any data
    Then I should see validation messages for all mandatory fields on the accounts form

@CreateAccount-SuccessfullySave
Scenario: Successfully save an Account
    Given I am on the Account form
    When I populate all mandatory fields with valid data on the account form
    And I select the save button on the account form
    Then The Account should be saved successfully
