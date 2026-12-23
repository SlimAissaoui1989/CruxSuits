@addressTypes
Feature: Address type creation

  Scenario Outline: Create an address type for one or both owner types
    Given valid address type data with natural person availability <naturalPerson> and organisation availability <organisation>
    When the client creates the address type
    Then the address type response status is 201
    And the created address type has a generated ID
    And the address type is available for natural persons <naturalPerson> and organisations <organisation>
    Examples:
      | naturalPerson | organisation |
      | true          | false        |
      | false         | true         |
      | true          | true         |

  @shared_db
  Scenario: Reject an address type unavailable to every owner type
    Given address type data with natural person availability false and organisation availability false
    When the client creates the address type
    Then the address type response status is 400

