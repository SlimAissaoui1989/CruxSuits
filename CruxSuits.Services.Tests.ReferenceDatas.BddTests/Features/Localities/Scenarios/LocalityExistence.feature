@localities
Feature: Locality existence

  @shared_db
  Scenario Outline: Check whether a locality ID exists
    When the client checks whether locality "<id>" exists
    Then the locality response status is 200
    And the locality existence result is <expected>
    Examples:
      | id | expected |
      | TN-TU-BRD | true |
      | TN-TU-ZZZZ | false |

  Scenario: Return false for a soft-deleted locality
    When the client deletes locality "BRD" in country "TN" and area "TU"
    Then the locality response status is 204
    When the client checks whether locality "TN-TU-BRD" exists
    Then the locality response status is 200
    And the locality existence result is false
