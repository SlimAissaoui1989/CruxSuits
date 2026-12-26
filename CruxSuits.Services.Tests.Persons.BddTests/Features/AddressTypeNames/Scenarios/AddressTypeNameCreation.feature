@addressTypeNames
Feature: Address type name creation
  Address type names can be added for supported languages.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario Outline: Create an address type name
    Given address type 4 exists
    And no translation exists for address type 4 in language "<language>"
    When the client creates an address type name "<name>" in language "<language>"
    Then the response status is 201
    And the address type name is stored for address type 4 and language "<language>"
    And the stored name is "<name>"
    Examples:
      | language | name    |
      | en       | Home    |
      | fr       | Domicile|
      | ar       | المنزل  |

  @shared_db
  Scenario: Reject creating a duplicate address type name
    Given address type 4 already has a translation in language "en"
    When the client creates another translation for address type 4 in language "en"
    Then the response status is 409

  @shared_db
  Scenario: Reject creating a translation for a nonexistent address type
    Given address type 2147483647 does not exist
    When the client creates a translation for address type 2147483647
    Then the response status is 404

  @shared_db
  Scenario: Reject creating a translation for a nonexistent language
    Given address type 4 exists
    When the client creates a translation for language "XX"
    Then the response status is 400

  @shared_db
  Scenario Outline: Reject an address type name when the name is blank or whitespace-only
    Given address type 4 exists
    When the client creates an address type name with a <condition> "<field>"
    Then the response status is 400
    Examples:
      | condition       | field |
      | blank           | name  |
      | whitespace-only | name  |
