@administrativeAreas
Feature: Administrative area reading

  @shared_db
  Scenario: List the areas of Tunisia
    When the client lists administrative areas in country "TN"
    Then the administrative area response status is 200
    And the administrative area response contains 2 areas

  @shared_db
  Scenario: Get Sfax by its short code
    When the client requests administrative area "SF" in country "TN"
    Then the administrative area response status is 200
    And the administrative area response identifies "TN-SF" with code "SF"

  @shared_db
  Scenario: Return not found for an unknown area
    When the client requests administrative area "ZZ" in country "TN"
    Then the administrative area response status is 404
