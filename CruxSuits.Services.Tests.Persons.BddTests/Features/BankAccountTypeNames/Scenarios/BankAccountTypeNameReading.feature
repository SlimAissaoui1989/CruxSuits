@bankAccountTypeNames
Feature: Bank account type name reading
  Bank account type names provide localized names for each bank account type.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Get all names for a bank account type
    Given a bank account type has the following translations:
      | Language | Name           |
      | en       | Checking       |
      | fr       | Compte courant |
      | ar       | حساب جاري      |
    When the client requests all names for the bank account type
    Then the response status is 200
    And the response contains 3 bank account type names
    And each bank account type name contains its language and name

  @shared_db
  Scenario: Return not found when the bank account type does not exist
    Given no bank account type exists with the requested ID
    When the client requests all names for the requested bank account type
    Then the response status is 404

  Scenario: Return an empty list when the bank account type has no translations
    Given a bank account type exists without translations
    When the client requests all names for the bank account type
    Then the response status is 200
    And the response contains 0 bank account type names

  @shared_db
  Scenario Outline: Get a bank account type name in a specific language
    Given a bank account type has a translation "<name>" in language "<language>"
    When the client requests the name for the bank account type and language "<language>"
    Then the response status is 200
    And the response contains the expected name "<name>"
    And the bank account type name response contains the bank account type and language "<language>"
    Examples:
      | language | name           |
      | en       | Checking       |
      | fr       | Compte courant |
      | ar       | حساب جاري      |

  Scenario: Return not found when a translation does not exist
    Given a bank account type has no translation in language "fr"
    When the client requests the name for the bank account type and language "fr"
    Then the response status is 404
