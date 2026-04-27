Feature: Campaign

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateCampaign-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create Campaign
    Given I Navigate to the active campaign view
    And I select the new button to create a new campaign
    When I select the save button without entering any data on the campaign form
    Then I should see validation messages for all mandatory fields on the campaign form

@CreateCampaign-SuccessfullySave
Scenario: Successfully save a Campaign
    Given I am on the campaign form
    When I populate all mandatory fields with valid data on the campaign form
    And I select the save button on the campaign form
    Then The campaign should be saved successfully
