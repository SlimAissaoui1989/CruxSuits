# Assumption: a future Currency controller will use the @currencies tag.
@currencies
Feature: Currency update
  Currency details can be updated in the reference data catalog.

  # Assumptions: numeric code, symbol, decimal separator, and minor unit are editable; ID is unchanged; success returns HTTP 204 and the updated values can be retrieved.
  Scenario: Update a currency
    Given the test currency "QXZ" exists with numeric code "993", symbol "¤", decimal separator "." and minor unit 2
    When the client updates currency "QXZ" with numeric code "998", symbol "Q", decimal separator "," and minor unit 0
    Then the currency API response status is 204
    And the updated currency details contain id "QXZ", numeric code "998", symbol "Q", decimal separator "," and minor unit 0

  # Assumption: updating an unknown currency ID returns HTTP 404.

  @shared_db
  Scenario: Return not found when updating an unknown currency
    When the client updates currency "ZZZ" with numeric code "997", symbol "¤", decimal separator "." and minor unit 2
    Then the currency API response status is 404

  # Assumptions: NumericCode uniqueness applies to updates and a conflict returns HTTP 409.

  @shared_db
  Scenario: Reject an update that uses another currency's numeric code
    Given the test currency "USD" exists with numeric code "840"
    And the test currency "QXZ" exists with numeric code "993"
    When the client updates currency "QXZ" with numeric code "840", symbol "Q", decimal separator "," and minor unit 0
    Then the currency API response status is 409
