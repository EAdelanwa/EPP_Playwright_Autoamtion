Feature: Accounts

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateAccount-SuccessfullySave
Scenario: Successfully save an Account
    Given I am on the Account form
    When I populate all mandatory fields with valid data on the account form
    And I select the save button on the account form
    Then The Account should be saved successfully
