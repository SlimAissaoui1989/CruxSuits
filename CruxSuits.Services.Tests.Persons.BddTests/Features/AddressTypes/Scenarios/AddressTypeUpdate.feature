@addressTypes
Feature: Address type update

  Scenario Outline: Update the availability of an existing address type
    Given an address type exists
    When the client updates the address type with natural person availability <naturalPerson> and organisation availability <organisation>
    Then the address type response status is 204
    And the address type is available for natural persons <naturalPerson> and organisations <organisation>
    Examples:
      | naturalPerson | organisation |
      | true          | false        |
      | false         | true         |
      | true          | true         |

  @shared_db
  Scenario: Reject an update that makes the address type unavailable to every owner type
    Given an address type exists
    When the client updates the address type with natural person availability false and organisation availability false
    Then the address type response status is 400

  @shared_db
  Scenario: Return not found when updating an unknown address type
    Given no address type exists with the requested ID
    When the client updates the address type with natural person availability true and organisation availability true
    Then the address type response status is 404

  @shared_db
  Scenario: Return not found when updating a deleted address type
    Given a deleted address type exists
    When the client updates the address type with natural person availability true and organisation availability true
    Then the address type response status is 404

