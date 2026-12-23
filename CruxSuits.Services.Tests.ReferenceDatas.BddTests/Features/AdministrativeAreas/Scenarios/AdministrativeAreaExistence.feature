@administrativeAreas
Feature: Administrative area existence

  @shared_db
  Scenario Outline: Check whether a administrative area ID exists
    When the client checks whether administrative area "<id>" exists
    Then the administrative area response status is 200
    And the administrative area existence result is <expected>
    Examples:
      | id | expected |
      | TN-SF | true |
      | TN-ZZ | false |

  Scenario: Return false for a soft-deleted administrative area
    When the client deletes administrative area "SF" in country "TN"
    Then the administrative area response status is 204
    When the client checks whether administrative area "TN-SF" exists
    Then the administrative area response status is 200
    And the administrative area existence result is false
