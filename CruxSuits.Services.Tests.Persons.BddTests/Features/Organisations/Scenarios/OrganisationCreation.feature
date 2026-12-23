@organisations
Feature: Organisation creation
  Organisations are created with a display name and type.

  Scenario: Create an organisation with valid data
    When the client creates an organisation named "Northwind Group" with alternate name "Northwind"
    Then the organisation response status is 201

  @shared_db
  Scenario: Reject an organisation without a display name
    When the client creates an organisation without a display name
    Then the organisation response status is 400
