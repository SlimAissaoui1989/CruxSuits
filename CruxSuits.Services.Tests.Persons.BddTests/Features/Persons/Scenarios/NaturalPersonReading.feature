@persons
Feature: NaturalPerson reading

  @shared_db
  Scenario: List existing people
    Given a person named "Alice Martin" exists
    When the client lists people
    Then the person response status is 200
    And the person response includes the existing person

  Scenario: List people when none exist
    Given no people exist
    When the client lists people
    Then the person response status is 200
    And the person response is an empty JSON array

  @shared_db
  Scenario: Get an existing person by ID
    Given a person named "Alice Martin" exists
    When the client requests the existing person by ID
    Then the person response status is 200
    And the person response identifies the existing person as "Alice Martin"

  @shared_db
  Scenario: Get an unknown person by ID
    When the client requests a person with an unknown ID
    Then the person response status is 404
