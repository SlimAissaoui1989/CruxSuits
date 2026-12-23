@organisations
Feature: Organisation reading

  @shared_db
  Scenario: List existing organisations
    Given an organisation named "Northwind Group" exists
    When the client lists organisations
    Then the organisation response status is 200
    And the organisation response includes the existing organisation

  Scenario: List organisations when none exist
    Given no organisations exist
    When the client lists organisations
    Then the organisation response status is 200
    And the organisation response is an empty JSON array

  @shared_db
  Scenario: Get an existing organisation by ID
    Given an organisation named "Northwind Group" exists
    When the client requests the existing organisation by ID
    Then the organisation response status is 200
    And the organisation response identifies the existing organisation as "Northwind Group"

  @shared_db
  Scenario: Return not found for an unknown organisation ID
    When the client requests an organisation with an unknown ID
    Then the organisation response status is 404
