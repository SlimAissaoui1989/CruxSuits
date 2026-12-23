@organisations
Feature: Organisation update

  Scenario: Update an existing organisation
    Given an organisation named "Northwind Group" exists
    When the client updates the existing organisation name to "Northwind International"
    Then the organisation response status is 204
    And the existing organisation has the name "Northwind International"

  @shared_db
  Scenario: Reject an organisation update without a display name
    Given an organisation named "Northwind Group" exists
    When the client updates the existing organisation without a display name
    Then the organisation response status is 400

  @shared_db
  Scenario: Return not found when updating an unknown organisation ID
    When the client updates an organisation with an unknown ID using valid data
    Then the organisation response status is 404
