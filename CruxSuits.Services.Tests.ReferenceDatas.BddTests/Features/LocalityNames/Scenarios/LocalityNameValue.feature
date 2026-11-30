@locality_name_details
Feature: Locality name value

  Scenario: A service reads one translated locality name
    When the service requests the locality name value for "TN-TU-BRD" in "fr"
    Then the locality name value status is 200
    And the locality name value is "Le Bardo"

  Scenario Outline: A service requests a missing locality name
    When the service requests the locality name value for "<id>" in "<language>"
    Then the locality name value status is 404

    Examples:
      | id | language |
      | TN-TU-ZZZZ | fr |
      | TN-TU-BRD | zz |
