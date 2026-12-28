@bankAccountTypes
Feature: Bank account type creation

  Scenario Outline: Create a bank account type for one or both owner types
    Given valid bank account type data with natural person availability <naturalPerson> and organisation availability <organisation>
    When the client creates the bank account type
    Then the bank account type response status is 201
    And the created bank account type has a generated ID
    And the bank account type is available for natural persons <naturalPerson> and organisations <organisation>
    Examples:
      | naturalPerson | organisation |
      | true          | false        |
      | false         | true         |
      | true          | true         |

  @shared_db
  Scenario: Reject a bank account type unavailable to every owner type
    Given bank account type data with natural person availability false and organisation availability false
    When the client creates the bank account type
    Then the bank account type response status is 400
