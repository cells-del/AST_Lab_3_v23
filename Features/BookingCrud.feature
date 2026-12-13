Feature: Restful-booker CRUD operations
  As a QA engineer
  I want to test the booking API of restful-booker
  So that I am sure that create, read, update and delete operations work correctly

  Background:
    Given the restful-booker API is available

  Scenario: Get the list of booking ids
    When I request the list of bookings
    Then the response status code is 200
    And the response is a non-empty JSON array

  Scenario: Create a booking
    Given I have booking data for "Jim" "Brown"
    When I create the booking
    Then the response status code is 200
    And the response contains a booking id
    And the JSON field "firstname" equals "Jim"
    And the JSON field "lastname" equals "Brown"
    And the JSON field "totalprice" equals "111"

  Scenario: Read a booking by id
    Given a booking exists for "Sally" "Brown"
    When I get the booking by id
    Then the response status code is 200
    And the JSON field "firstname" equals "Sally"
    And the JSON field "lastname" equals "Brown"

  Scenario: Update a booking (PUT)
    Given I am authenticated as admin
    And a booking exists for "Jim" "Brown"
    When I update the booking with firstname "Anna" and lastname "Smith"
    Then the response status code is 200
    And the JSON field "firstname" equals "Anna"
    And the JSON field "lastname" equals "Smith"

  Scenario: Partially update a booking (PATCH)
    Given I am authenticated as admin
    And a booking exists for "Jim" "Brown"
    When I partially update the booking firstname to "Maria"
    Then the response status code is 200
    And the JSON field "firstname" equals "Maria"
    And the JSON field "lastname" equals "Brown"

  Scenario: Delete a booking
    Given I am authenticated as admin
    And a booking exists for "Jim" "Brown"
    When I delete the booking
    Then the response status code is 201
    When I get the booking by id
    Then the response status code is 404

  Scenario: Authentication with wrong credentials is rejected
    When I request an auth token with username "admin" and password "wrong"
    Then the JSON field "reason" equals "Bad credentials"
