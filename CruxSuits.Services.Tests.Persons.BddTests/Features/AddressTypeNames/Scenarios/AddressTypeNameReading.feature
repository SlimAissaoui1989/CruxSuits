@addressTypeNames
Feature: Address type name reading
  Address type names provide localized names for each address type.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Get all names for an address type
    Given address type 4 has the following translations:
      | Language | Name   |
      | en       | Home   |
      | fr       | Domicile |
      | ar       | المنزل |
    When the client requests all names for address type 4
    Then the response status is 200
    And the response contains 3 address type names
    And each address type name contains its language and name

  @shared_db
  Scenario: Return not found when the address type does not exist
    Given address type 2147483647 does not exist
    When the client requests all names for address type 2147483647
    Then the response status is 404

  Scenario: Return an empty list when the address type has no translations
    Given address type 7 exists without translations
    When the client requests all names for address type 7
    Then the response status is 200
    And the response contains 0 address type names

  @shared_db
  Scenario Outline: Get an address type name in a specific language
    Given address type 1 has a translation in language "<language>"
    When the client requests the name for address type 1 and language "<language>"
    Then the response status is 200
    And the response contains the expected name "<name>"
    And the address type name response contains address type 1 and language "<language>"
    Examples:
      | language | name             |
      | en       | Registered Office |
      | fr       | Siège social     |
      | ar       | المكتب المسجل    |

  Scenario: Return not found when a translation does not exist
    Given address type 7 has no translation in language "fr"
    When the client requests the name for address type 7 and language "fr"
    Then the response status is 404
