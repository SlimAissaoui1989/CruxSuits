@addressTypes
Feature: Address type deletion

  Scenario: Delete an existing address type
    Given an address type exists
    When the client deletes the address type
    Then the address type response status is 204
    And the address type is no longer available for reading

  Scenario: Preserve existing addresses when their address type is deleted
    Given an address exists with the requested address type
    When the client deletes the address type
    Then the address type response status is 204
    And the existing address is still readable
    And the address type is no longer available for new addresses

  @shared_db
  Scenario: Return not found when deleting an unknown address type
    Given no address type exists with the requested ID
    When the client deletes the address type
    Then the address type response status is 404

  @shared_db
  Scenario: Return not found when deleting an already deleted address type
    Given a deleted address type exists
    When the client deletes the address type
    Then the address type response status is 404
