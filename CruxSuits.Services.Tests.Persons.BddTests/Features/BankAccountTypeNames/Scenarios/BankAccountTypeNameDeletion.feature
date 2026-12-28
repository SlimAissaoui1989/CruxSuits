@bankAccountTypeNames
Feature: Bank account type name deletion
  Bank account type name translations can be deleted.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Delete a bank account type name
    Given a bank account type has a translation in language "en"
    When the client deletes the translation for the bank account type and language "en"
    Then the response status is 204
    And the translation no longer exists

  Scenario: Return not found when deleting a missing translation
    Given a bank account type has no translation in language "en"
    When the client deletes the translation for the bank account type and language "en"
    Then the response status is 404
