@organisations
Feature: Organisation deletion

  Scenario: Remove an existing organisation
    Given an organisation named "Northwind Group" exists
    When the client removes the existing organisation by ID
    Then the organisation response status is 204

  @shared_db
  Scenario: Return not found when removing an unknown organisation ID
    When the client removes an organisation with an unknown ID
    Then the organisation response status is 404
