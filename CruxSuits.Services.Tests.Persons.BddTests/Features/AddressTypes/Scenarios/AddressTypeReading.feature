@addressTypes
Feature: Address type reading
  Clients can read localized address types and select types suitable for a natural person or organisation.

  @shared_db
  Scenario Outline: List address types in the requested language
    Given the standard address types exist
    When the client lists address types in language "<language>"
    Then the address type response status is 200
    And the address type list contains type 1 named "<organisationType>"
    And the address type list contains type 4 named "<personType>"
    Examples:
      | language | organisationType | personType |
      | en       | Registered Office | Home       |
      | fr       | Siège social      | Domicile   |
      | ar       | المكتب المسجل    | المنزل     |

  @shared_db
  Scenario: List address types available for natural persons
    Given the standard address types exist
    When the client lists address types for natural persons in language "en"
    Then the address type response status is 200
    And the address type list contains only types available for natural persons
    And the address type list contains type 4 named "Home"

  @shared_db
  Scenario: List address types available for organisations
    Given the standard address types exist
    When the client lists address types for organisations in language "en"
    Then the address type response status is 200
    And the address type list contains only types available for organisations
    And the address type list contains type 1 named "Registered Office"

  @shared_db
  Scenario Outline: Include a type available for both owner types
    Given an address type named "Shared address" is available for natural persons and organisations
    When the client lists address types for <ownerType> in language "en"
    Then the address type response status is 200
    And the address type list contains the shared address type
    Examples:
      | ownerType      |
      | natural persons |
      | organisations   |

  Scenario: Return an empty array when no address types exist
    Given no address types exist
    When the client lists address types in language "en"
    Then the address type response status is 200
    And the address type response is an empty JSON array

  @shared_db
  Scenario: Exclude deleted address types
    Given a deleted address type exists
    When the client lists address types in language "en"
    Then the address type response status is 200
    And the deleted address type is absent from the response

  @shared_db
  Scenario Outline: Read an existing address type in the requested language
    Given the standard address types exist
    When the client requests address type 4 in language "<language>"
    Then the address type response status is 200
    And the address type response identifies type 4 as "<name>"
    Examples:
      | language | name    |
      | en       | Home    |
      | fr       | Domicile|
      | ar       | المنزل  |

  @shared_db
  Scenario: Return not found for an unknown address type
    When the client requests address type 2147483647 in language "en"
    Then the address type response status is 404

  @shared_db
  Scenario: Return not found for a deleted address type
    Given a deleted address type exists
    When the client requests the deleted address type in language "en"
    Then the address type response status is 404
