@administrative_area_name_details
Feature: Administrative area name value

  Scenario: A service reads one translated administrative area name
    When the service requests the administrative area name value for "TN-SF" in "fr"
    Then the administrative area name value status is 200
    And the administrative area name value is "Gouvernorat de Sfax"

  Scenario Outline: A service requests a missing administrative area name
    When the service requests the administrative area name value for "<id>" in "<language>"
    Then the administrative area name value status is 404

    Examples:
      | id | language |
      | TN-ZZZ | fr |
      | TN-SF | zz |
