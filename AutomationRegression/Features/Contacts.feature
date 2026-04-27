Feature: Contacts

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateContact-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create Contact
    Given I Navigate to the active Contact view
    And I select the new button to create a new Contact
    When I select the save button without entering any data on the contact form
    Then I should see validation messages for all mandatory fields on the contact form
