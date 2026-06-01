Feature: Contacts

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateContact-SuccessfullySave
Scenario: Successfully save a Contact
    Given I am on the contact form
    When I populate all mandatory fields with valid data on the contact form
    And I select the save button on the contact form
    Then The Contact should be saved successfully
