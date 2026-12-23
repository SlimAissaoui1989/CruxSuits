  @countryNames
Feature: Country name value

  @shared_db
  Scenario: A service reads one translated country name
    When the service requests the country name value for "TN" in "fr"
    Then the country name value status is 200
    And the country name value is "Tunisie"

  @shared_db
  Scenario Outline: A service requests a missing country name
    When the service requests the country name value for "<id>" in "<language>"
    Then the country name value status is 404

    Examples:
      | id | language |
      | ZZ | fr |
      | TN | zz |
