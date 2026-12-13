Feature: Dog CEO public API (category Animals)
  As a QA engineer
  I want to test the public Dog API
  So that I am sure that it returns correct data about dog breeds and images

  Scenario: Get the list of all breeds
    When I request the list of all dog breeds
    Then the response status code is 200
    And the JSON field "status" equals "success"
    And the breed list contains "hound"

  Scenario: Get a random dog image
    When I request a random dog image
    Then the response status code is 200
    And the JSON field "status" equals "success"
    And the image URL points to the Dog CEO image host

  Scenario: Get several random dog images
    When I request 3 random dog images
    Then the response status code is 200
    And the response contains exactly 3 images

  Scenario Outline: Get images of a specific breed
    When I request images of the breed "<breed>"
    Then the response status code is 200
    And the JSON field "status" equals "success"
    And the response contains a non-empty list of images

    Examples:
      | breed  |
      | hound  |
      | husky  |
      | pug    |

  Scenario: Request images of a non-existing breed
    When I request images of the breed "notabreed"
    Then the response status code is 404
    And the JSON field "status" equals "error"
