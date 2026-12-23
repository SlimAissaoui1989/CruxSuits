@addresses
Feature: Address deletion

  Scenario Outline: Delete an address belonging to the requested owner
    Given the requested <ownerType> owns the address
    When the client deletes the requested address for the <ownerType>
    Then the address response status is 204
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario: Return not found when deleting an unknown address
    Given the requested person exists
    And no address exists with the requested ID
    When the client deletes the requested address for the person
    Then the address response status is 404

  @shared_db
  Scenario Outline: Return not found when deleting an address belonging to another owner
    Given the requested <ownerType> exists
    And the requested address belongs to a different <otherOwnerType>
    When the client deletes the requested address for the <ownerType>
    Then the address response status is 404
    Examples:
      | ownerType    | otherOwnerType |
      | person       | person         |
      | person       | organisation   |
      | organisation | person         |
      | organisation | organisation   |
