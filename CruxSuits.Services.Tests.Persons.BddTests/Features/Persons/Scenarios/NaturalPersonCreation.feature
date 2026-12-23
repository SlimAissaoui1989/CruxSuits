@persons
Feature: NaturalPerson creation

  Scenario Outline: Create a person with valid first and last names
    When the client creates a person with first name "<firstName>" and last name "<lastName>"
    Then the person response status is 201
    Examples:
      | firstName  | lastName    |
      | Alice      | Martin      |
      | Élodie     | Dùpont      |
      | أمينة      | منصور       |
      | Alice Jo   | De Martin   |
      | D'Arcy     | O'Neil      |
      | Anne-Marie | Smith-Jones |

  @shared_db
  Scenario Outline: Reject a person whose first or last name contains a disallowed character
    When the client creates a person with first name "<firstName>" and last name "<lastName>"
    Then the person response status is 400
    Examples:
      | firstName | lastName |
      | Al1ce     | Martin   |
      | Ali.ce    | Martin   |
      | Alice     | Mart1n   |
      | Alice     | Mar.tin  |
