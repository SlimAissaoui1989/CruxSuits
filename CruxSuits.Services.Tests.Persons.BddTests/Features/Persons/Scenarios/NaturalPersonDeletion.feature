@persons
Feature: NaturalPerson deletion

  Scenario: Remove an existing person
    Given a person named "Alice Martin" exists
    When the client removes the existing person by ID
    Then the person response status is 204

  @shared_db
  Scenario: Remove a person with an unknown ID
    When the client removes a person with an unknown ID
    Then the person response status is 404
