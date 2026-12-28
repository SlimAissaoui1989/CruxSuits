@bankAccounts
Feature: Bank account deletion

  Scenario Outline: Delete a bank account belonging to the requested owner
    Given the requested <ownerType> owns the bank account
    When the client deletes the requested bank account for the <ownerType>
    Then the bank account response status is 204
    And the bank account is no longer available for the requested owner
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Return not found when deleting a bank account for an unknown owner
    Given no <ownerType> exists with the requested ID
    When the client deletes the requested bank account for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Return not found when deleting an unknown bank account
    Given the requested <ownerType> exists
    And no bank account exists with the requested ID
    When the client deletes the requested bank account for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Return not found when deleting a bank account belonging to another owner
    Given the requested <ownerType> exists
    And the requested bank account belongs to a different <otherOwnerType>
    When the client deletes the requested bank account for the <ownerType>
    Then the bank account response status is 404
    And the other owner's bank account remains unchanged
    Examples:
      | ownerType    | otherOwnerType |
      | person       | person         |
      | person       | organisation   |
      | organisation | person         |
      | organisation | organisation |
