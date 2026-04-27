Feature: Lead

Background:
    Given I navigate to the EPP app
    And I login with my valid credentials

@CreateLead-ValidateMandatoryFields
Scenario: Validate Mandatory fields - Create lead
    Given I Navigate to the active lead view
    And I select the new button to create a new Lead
    When I select the save button without entering any data
    Then I should see validation messages for all mandatory fields

@CreateLead-SuccessfullySave
Scenario: Successfully save a lead
    Given I am on the lead form
    When I populate all mandatory fields with valid data
    And I select the save button
    Then The lead should be saved successfully

@CreateLead-ValidateAdditionalFields
Scenario: Validate MVA Likelihood to Convert and Status fields are present on the lead form
    Given I am on the lead form
    Then I should see the MVA Likelihood to Convert and Status fields on the lead form

@CreateLead-LostStatus-ValidateConfirmationDialog
Scenario: Validate lost status confirmation dialog is displayed
    Given I am on the lead form
    When I select Lost as the lead status
    Then I should see a lost status confirmation dialog

@PromoteLead-LostStatus-ValidateCannotPromote
Scenario: Validate a lead with Lost status cannot be promoted to a project
    Given I am on the lead form
    When I fill in the lead name for the promotion test
    And I select Heat as the lead sector
    And I select UK Wide as the lead region
    And I select Lost as the lead status
    And I confirm the lost status dialog
    And I save the lead for promotion
    And I promote the lead to a project
    Then I should see that the lead cannot be promoted due to lost status

@PromoteLead-ActiveStatus-ValidateCanPromote
Scenario: Validate a lead with an active status can be promoted to a project
    Given I am on the lead form
    When I fill in the lead name for the promotion test
    And I select Heat as the lead sector
    And I select UK Wide as the lead region
    And I select New as the lead status
    And I save the lead for promotion
    And I promote the lead to a project
    Then I should see the lead was promoted to a project successfully
