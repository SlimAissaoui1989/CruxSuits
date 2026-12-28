@bankAccountTypes
Feature: Bank account type update

  Scenario Outline: Update the availability of an existing bank account type
    Given a bank account type exists
    When the client updates the bank account type with natural person availability <naturalPerson> and organisation availability <organisation>
    Then the bank account type response status is 204
    And the bank account type is available for natural persons <naturalPerson> and organisations <organisation>
    Examples:
      | naturalPerson | organisation |
      | true          | false        |
      | false         | true         |
      | true          | true         |

  @shared_db
  Scenario: Reject an update that makes the bank account type unavailable to every owner type
    Given a bank account type exists
    When the client updates the bank account type with natural person availability false and organisation availability false
    Then the bank account type response status is 400

  @shared_db
  Scenario: Return not found when updating an unknown bank account type
    Given no bank account type exists with the requested ID
    When the client updates the bank account type with natural person availability true and organisation availability true
    Then the bank account type response status is 404

  @shared_db
  Scenario: Return not found when updating a deleted bank account type
    Given a deleted bank account type exists
    When the client updates the bank account type with natural person availability true and organisation availability true
    Then the bank account type response status is 404
