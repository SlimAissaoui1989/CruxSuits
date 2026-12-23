@addresses
Feature: Address reading
  List addresses and read an address belonging to a person or organisation.

  @shared_db
  Scenario: List a person's addresses when the person exists
    Given a person with addresses exists
    When the client lists addresses for that person
    Then the address response status is 200

  @shared_db
  Scenario: Return not found when listing addresses for a person that does not exist
    Given no person exists with the requested ID
    When the client lists addresses for that person
    Then the address response status is 404

  @shared_db
  Scenario: List an organisation's addresses when addresses exist
    Given an organisation with addresses exists
    When the client lists addresses for that organisation
    Then the address response status is 200

  @shared_db
  Scenario: Return not found when listing addresses for an organisation that does not exist
    Given no organisation exists with the requested ID
    When the client lists addresses for that organisation
    Then the address response status is 404

  @shared_db
  Scenario: Return an empty array when no addresses exist
    Given the requested person or organisation exists without addresses
    When the client lists addresses for that person or organisation
    Then the address response status is 200
    And the address response is an empty JSON array

  @shared_db
  Scenario: Return not found for an unsupported person base type
    When the client lists addresses using an unsupported person base type
    Then the address response status is 404

  @shared_db
  Scenario: Read an address belonging to a person
    Given a person has an address
    When the client reads that address for the person
    Then the address response status is 200

  @shared_db
  Scenario: Return not found when the address does not belong to the person
    Given a person does not own the requested address
    When the client reads that address for the person
    Then the address response status is 404

  @shared_db
  Scenario: Read an address belonging to an organisation
    Given an organisation has an address
    When the client reads that address for the organisation
    Then the address response status is 200

  @shared_db
  Scenario: Return not found when the address does not belong to the organisation
    Given an organisation does not own the requested address
    When the client reads that address for the organisation
    Then the address response status is 404

  @shared_db
  Scenario: Return not found for an unknown address
    Given no address exists with the requested ID
    When the client reads that address
    Then the address response status is 404
