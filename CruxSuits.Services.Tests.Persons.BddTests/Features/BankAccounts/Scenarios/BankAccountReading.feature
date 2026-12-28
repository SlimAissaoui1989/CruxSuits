@bankAccounts
Feature: Bank account reading
  List bank accounts and read a bank account belonging to a person or organisation.

  @shared_db
  Scenario Outline: List an owner's bank accounts
    Given an existing <ownerType> with bank accounts
    When the client lists bank accounts for the <ownerType>
    Then the bank account response status is 200
    And the response contains the requested owner's bank accounts
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Return not found when listing bank accounts for an unknown owner
    Given no <ownerType> exists with the requested ID
    When the client lists bank accounts for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Return an empty list when an owner has no bank accounts
    Given an existing <ownerType> without bank accounts
    When the client lists bank accounts for the <ownerType>
    Then the bank account response status is 200
    And the bank account response is an empty JSON array
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Read a bank account belonging to the requested owner
    Given the requested <ownerType> owns the bank account
    When the client reads the requested bank account for the <ownerType>
    Then the bank account response status is 200
    And the response contains the requested bank account data
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Return not found when reading a bank account belonging to another owner
    Given the requested <ownerType> exists
    And the requested bank account belongs to a different <otherOwnerType>
    When the client reads the requested bank account for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    | otherOwnerType |
      | person       | person         |
      | person       | organisation   |
      | organisation | person         |
      | organisation | organisation |

  @shared_db
  Scenario Outline: Return not found when reading an unknown bank account
    Given the requested <ownerType> exists
    And no bank account exists with the requested ID
    When the client reads the requested bank account for the <ownerType>
    Then the bank account response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |
