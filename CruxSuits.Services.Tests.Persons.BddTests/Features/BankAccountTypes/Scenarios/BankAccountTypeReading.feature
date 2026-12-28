@bankAccountTypes
Feature: Bank account type reading

  @shared_db
  Scenario Outline: List bank account types for an owner kind
    Given bank account types are available for natural persons, organisations, and both
    When the client lists bank account types for <ownerType>
    Then the bank account type response status is 200
    And the list contains only bank account types available for <ownerType>
    And the list includes the bank account type available to both
    Examples:
      | ownerType       |
      | natural persons |
      | organisations   |

  Scenario: Return an empty array when no bank account types exist
    Given no bank account types exist
    When the client lists bank account types
    Then the bank account type response status is 200
    And the bank account type response is an empty JSON array

  @shared_db
  Scenario: Exclude deleted bank account types
    Given a deleted bank account type exists
    When the client lists bank account types
    Then the bank account type response status is 200
    And the deleted bank account type is absent from the response

  @shared_db
  Scenario: Read an existing bank account type
    Given a bank account type exists
    When the client requests the bank account type
    Then the bank account type response status is 200
    And the response identifies the requested bank account type

  @shared_db
  Scenario: Return not found for an unknown bank account type
    Given no bank account type exists with the requested ID
    When the client requests the bank account type
    Then the bank account type response status is 404

  @shared_db
  Scenario: Return not found for a deleted bank account type
    Given a deleted bank account type exists
    When the client requests the bank account type
    Then the bank account type response status is 404
