@addresses
Feature: Address update

  Scenario Outline: Update an address belonging to the requested owner
    Given the requested <ownerType> owns the address
    When the client updates the requested address for the <ownerType> with valid data
    Then the address response status is 204
    And the address reflects the requested changes
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Reject an update with invalid address data
    Given the requested person owns the address
    When the client updates the requested address for the person with <invalidData>
    Then the address response status is 400
    Examples:
      | invalidData             |
      | no street address       |
      | an unknown address type |

  @shared_db
  Scenario Outline: Reject an address type reserved for the other owner type
    Given the requested <ownerType> owns the address
    When the client updates the requested address for the <ownerType> with a type reserved for a <otherOwnerType>
    Then the address response status is 400
    Examples:
      | ownerType    | otherOwnerType |
      | person       | organisation   |
      | organisation | person         |

  @shared_db
  Scenario Outline: Return not found when updating an address for an unknown owner
    Given no <ownerType> exists with the requested ID
    When the client updates the requested address for the <ownerType> with valid data
    Then the address response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Return not found when updating an unknown address
    Given the requested <ownerType> exists
    And no address exists with the requested ID
    When the client updates the requested address for the <ownerType> with valid data
    Then the address response status is 404
    Examples:
      | ownerType    |
      | person       |
      | organisation |

  @shared_db
  Scenario Outline: Return not found when updating an address belonging to another owner
    Given the requested <ownerType> exists
    And the requested address belongs to a different <otherOwnerType>
    When the client updates the requested address for the <ownerType> with valid data
    Then the address response status is 404
    Examples:
      | ownerType    | otherOwnerType |
      | person       | person         |
      | person       | organisation   |
      | organisation | person         |
      | organisation | organisation   |
