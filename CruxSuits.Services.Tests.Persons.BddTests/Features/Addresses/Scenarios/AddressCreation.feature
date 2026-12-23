@addresses
Feature: Address creation

  Scenario Outline: Create an address for an existing owner
    Given an existing <ownerType> and valid address data for that owner type
    When the client creates the address for the <ownerType>
    Then the address response status is 201
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario: Reject an address without a street address
    Given an existing person and address data without a street address
    When the client creates the address for the person
    Then the address response status is 400

  @shared_db
  Scenario: Reject an unknown address type
    Given an existing person and address data with an unknown address type
    When the client creates the address for the person
    Then the address response status is 400

  @shared_db
  Scenario Outline: Reject an address type reserved for the other owner type
    Given an existing <ownerType> and address data with a type reserved for a <otherOwnerType>
    When the client creates the address for the <ownerType>
    Then the address response status is 400
    Examples:
      | ownerType    | otherOwnerType |
      | person       | organisation   |
      | organisation | person         |

  @shared_db
  Scenario Outline: Return not found when creating an address for an unknown owner
    Given no <ownerType> exists with the requested ID
    And the address data is valid for the requested owner type
    When the client creates the address for the <ownerType>
    Then the address response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |
