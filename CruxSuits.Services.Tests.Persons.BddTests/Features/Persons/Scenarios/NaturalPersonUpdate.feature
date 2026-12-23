@persons
Feature: NaturalPerson update

  Scenario: Update an existing person with valid names
    Given a person named "Alice Martin" exists
    When the client updates the existing person's first name to "Emma" and last name to "Bernard"
    Then the person response status is 204

  @shared_db
  Scenario: Reject an update with invalid data
    Given a person named "Alice Martin" exists
    When the client updates the existing person with an invalid payload
    Then the person response status is 400

  @shared_db
  Scenario: Update a person with an unknown ID
    When the client updates a person with an unknown ID using valid data
    Then the person response status is 404
