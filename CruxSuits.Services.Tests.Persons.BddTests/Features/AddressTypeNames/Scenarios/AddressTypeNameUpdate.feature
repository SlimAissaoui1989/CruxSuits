@addressTypeNames
Feature: Address type name update
  Only an address type name's designation (name) can be changed.

  Background:
    Given the supported languages are "en", "fr" and "ar"

  Scenario: Update an address type name
    Given address type 4 has the following translation:
      | Language | Name |
      | en       | Home |
    When the client updates the translation with:
      | Name            |
      | Home address    |
    Then the response status is 204
    And the updated address type name can be retrieved
    And the address type and language remain unchanged

  Scenario: Return not found when updating a missing translation
    Given address type 7 has no translation in language "en"
    When the client updates the translation for address type 7 and language "en"
    Then the response status is 404
