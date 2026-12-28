@bankAccountTypes
Feature: Bank account type deletion

  Scenario: Delete an existing bank account type
    Given a bank account type exists
    When the client deletes the bank account type
    Then the bank account type response status is 204
    And the bank account type is no longer available for reading

  @shared_db
  Scenario: Return not found when deleting an unknown bank account type
    Given no bank account type exists with the requested ID
    When the client deletes the bank account type
    Then the bank account type response status is 404

  @shared_db
  Scenario: Return not found when deleting an already deleted bank account type
    Given a deleted bank account type exists
    When the client deletes the bank account type
    Then the bank account type response status is 404
