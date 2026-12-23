@administrativeAreas
Feature: Administrative area deletion

  Scenario: Delete an administrative area
    Given administrative area "SF" in country "TN" has translations
    When the client deletes administrative area "SF" in country "TN"
    Then the administrative area response status is 204
    And administrative area "SF" in country "TN" can no longer be retrieved
    And administrative area "SF" and its localities have no translations

  @shared_db
  Scenario: Return not found for a missing area
    When the client deletes administrative area "ZZ" in country "TN"
    Then the administrative area response status is 404
