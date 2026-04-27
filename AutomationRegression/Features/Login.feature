Feature: Login

Validate login feature

@Login-Successfully
Scenario: Login successfully
	Given I navigate to the EPP app
	And I login with my valid credentials
	Then I am logged in successfully
