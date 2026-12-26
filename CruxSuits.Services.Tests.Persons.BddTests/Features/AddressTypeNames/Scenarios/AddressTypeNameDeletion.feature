@addressTypeNames
Feature: Address type name deletion
  Address type name translations can be deleted.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Delete an address type name
    Given address type 4 has a translation in language "en"
    When the client deletes the translation for address type 4 and language "en"
    Then the response status is 204
    And the translation no longer exists

  Scenario: Return not found when deleting a missing translation
    Given address type 7 has no translation in language "en"
    When the client deletes the translation for address type 7 and language "en"
    Then the response status is 404
