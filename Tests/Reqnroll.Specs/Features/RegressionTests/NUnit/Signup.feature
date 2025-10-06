Feature: Signup Functionality

  Scenario: User signs up successfully
    Given I am on the signup page
    When I enter all details: first name "john", last name "mattew", email "john123@example.com", password "Test@123", confirm password "Test@123" and click signup button
    Then I should see a signup confirmation

  Scenario: User signs up without email
    Given I am on the signup page
    When I enter first name "john", last name "mattew", password "Test@123", confirm password "Test@123"
    Then the signup button should remain disabled

  Scenario: User signs up without first name
    Given I am on the signup page
    When I enter last name "mattew", email "john@example.com", password "Test@123", confirm password "Test@123"
    Then the signup button should remain disabled

  Scenario: User signs up without last name
    Given I am on the signup page
    When I enter first name "john", email "john@example.com", password "Test@123", confirm password "Test@123"
    Then the signup button should remain disabled

  Scenario: User signs up without password
    Given I am on the signup page
    When I enter first name "john", last name "mattew", email "john@example.com", confirm password "Test@123"
    Then the signup button should remain disabled

  Scenario: User signs up without confirm password
    Given I am on the signup page
    When I enter first name "john", last name "mattew", email "john@example.com", password "Test@123"
    Then the signup button should remain disabled
