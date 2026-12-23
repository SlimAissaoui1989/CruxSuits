@countries
Feature: Country existence

  @shared_db
  Scenario Outline: Check whether a country ID exists
    When the client checks whether country "<id>" exists
    Then the country API response status is 200
    And the country existence result is <expected>
    Examples:
      | id | expected |
      | US | true |
      | ZZ | false |

  Scenario: Return false for a soft-deleted country
    Given the test-only country "QX" exists
    When the client deletes country "QX"
    Then the country API response status is 204
    When the client checks whether country "QX" exists
    Then the country API response status is 200
    And the country existence result is false
