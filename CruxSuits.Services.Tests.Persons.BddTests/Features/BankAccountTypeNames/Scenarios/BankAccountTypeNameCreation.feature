@bankAccountTypeNames
Feature: Bank account type name creation
  Bank account type names can be added for supported languages.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario Outline: Create a bank account type name
    Given a bank account type exists
    And no translation exists for the bank account type in language "<language>"
    When the client creates a bank account type name "<name>" in language "<language>"
    Then the response status is 201
    And the bank account type name is stored for the bank account type and language "<language>"
    And the stored name is "<name>"
    Examples:
      | language | name           |
      | en       | Checking       |
      | fr       | Compte courant |
      | ar       | حساب جاري      |

  @shared_db
  Scenario: Reject creating a duplicate bank account type name
    Given a bank account type has a translation in language "en"
    When the client creates another translation for the bank account type in language "en"
    Then the response status is 409

  @shared_db
  Scenario: Reject creating a translation for a nonexistent bank account type
    Given no bank account type exists with the requested ID
    When the client creates a translation for the requested bank account type
    Then the response status is 404

  @shared_db
  Scenario: Reject creating a translation for a nonexistent language
    Given a bank account type exists
    When the client creates a bank account type name in language "XX"
    Then the response status is 400

  @shared_db
  Scenario Outline: Reject a bank account type name when the name is blank or whitespace-only
    Given a bank account type exists
    When the client creates a bank account type name with a <condition> "name"
    Then the response status is 400
    Examples:
      | condition       |
      | blank           |
      | whitespace-only |
