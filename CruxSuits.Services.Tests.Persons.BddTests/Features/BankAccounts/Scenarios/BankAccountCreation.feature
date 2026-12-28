@bankAccounts
Feature: Bank account creation

  Scenario Outline: Create a bank account for an existing owner
    Given an existing <ownerType> and valid bank account data for that owner type
    When the client creates the bank account for the <ownerType>
    Then the bank account response status is 201
    And the bank account is stored for the requested owner
    And the stored bank account matches the requested data
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Reject an unknown bank account type
    Given an existing <ownerType> and bank account data with an unknown bank account type
    When the client creates the bank account for the <ownerType>
    Then the bank account response status is 400
    And no bank account is stored for the request
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Reject a bank account type reserved for the other owner type
    Given an existing <ownerType> and bank account data with a type reserved for a <otherOwnerType>
    When the client creates the bank account for the <ownerType>
    Then the bank account response status is 400
    And no bank account is stored for the request
    Examples:
      | ownerType    | otherOwnerType |
      | person       | organisation   |
      | organisation | person         |

  Scenario Outline: Return not found when creating a bank account for an unknown owner
    Given no <ownerType> exists with the requested ID
    And the bank account data is valid for the requested owner type
    When the client creates the bank account for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |
