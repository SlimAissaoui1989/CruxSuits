@bankAccountTypeNames
Feature: Bank account type name update
  Only a bank account type name's designation (name) can be changed.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Update a bank account type name
    Given a bank account type has the following translation:
      | Language | Name     |
      | en       | Checking |
    When the client updates the translation with:
      | Name             |
      | Checking account |
    Then the response status is 204
    And the updated bank account type name can be retrieved
    And the bank account type and language remain unchanged

  Scenario: Return not found when updating a missing translation
    Given a bank account type has no translation in language "en"
    When the client updates the translation for the bank account type and language "en"
    Then the response status is 404
