@bankAccounts
Feature: Bank account update

  Scenario Outline: Update a bank account belonging to the requested owner
    Given the requested <ownerType> owns the bank account
    When the client updates the requested bank account for the <ownerType> with valid data
    Then the bank account response status is 204
    And the bank account reflects the requested changes
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Reject an update with an unknown bank account type
    Given the requested <ownerType> owns the bank account
    When the client updates the requested bank account for the <ownerType> with an unknown bank account type
    Then the bank account response status is 400
    And the bank account remains unchanged
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Reject an update with a bank account type reserved for the other owner type
    Given the requested <ownerType> owns the bank account
    When the client updates the requested bank account for the <ownerType> with a type reserved for a <otherOwnerType>
    Then the bank account response status is 400
    And the bank account remains unchanged
    Examples:
      | ownerType    | otherOwnerType |
      | person       | organisation   |
      | organisation | person         |

  Scenario Outline: Return not found when updating a bank account for an unknown owner
    Given no <ownerType> exists with the requested ID
    When the client updates the requested bank account for the <ownerType> with valid data
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Return not found when updating an unknown bank account
    Given the requested <ownerType> exists
    And no bank account exists with the requested ID
    When the client updates the requested bank account for the <ownerType> with valid data
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  Scenario Outline: Return not found when updating a bank account belonging to another owner
    Given the requested <ownerType> exists
    And the requested bank account belongs to a different <otherOwnerType>
    When the client updates the requested bank account for the <ownerType> with valid data
    Then the bank account response status is 404
    And the other owner's bank account remains unchanged
    Examples:
      | ownerType    | otherOwnerType |
      | person       | person         |
      | person       | organisation   |
      | organisation | person         |
      | organisation | organisation |
