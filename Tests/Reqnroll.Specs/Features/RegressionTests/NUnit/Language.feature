Feature: Manage Languages
  A user can add, edit, or delete languages after logging in in a sequential flow.

  Background:
    Given I navigate to the login page
    And I login with email "subhavangalapudi@gmail.com" and password "Subha1982"
    And I am on the Home page

  # Step 1: Add first language
  Scenario: Add a single language
    When I click on the Add New button
    And I enter "Spanish" as the language name and "Basic" as the language level
    And I click on the Add button
    Then the language "Spanish" with level "Basic" should be listed in my languages

  # Step 2: Add multiple languages
  Scenario Outline: Add multiple languages
    When I click on the Add New button
    And I enter "<Language>" as the language name and "<Level>" as the language level
    And I click on the Add button
    Then the language "<Language>" with level "<Level>" should be listed in my languages

    Examples:
      | Language | Level           |
      | English  | Basic           |
      | Tamil    | Fluent          |
      | French   | Conversational  |

  # Step 3: Edit multiple languages
  Scenario Outline: Edit multiple languages
    When user edits Language "<Language>" and Language Level "<Level>"
    Then edited language "<Language>" with level "<Level>" should be updated in my languages

    Examples:
      | Language | Level           |
      | English  | Conversational  |
      | Tamil    | Basic           |
      | French   | Fluent          |


  # Step 4: Delete multiple languages
  Scenario Outline: Delete multiple languages
    When user deletes the Language "<Language>"
    Then the language "<Language>" with level "<Level>" should be deleted from my languages

    Examples:
      | Language | Level  |
      | French   | Fluent |

  # Step 5: Attempt to add a duplicate language
  Scenario: Add duplicate language
    When I click on the Add New button
    And I enter "Spanish" as the language name and "Basic" as the language level
    And I click on the Add button
    Then I should see an error message "already exist"

  # Step 6: Attempt to add a language without name
  Scenario: Add language with empty input
    When I click on the Add New button
    And I enter "" as the language name and "Intermediate" as the language level
    And I click on the Add button
    Then Adding without language is unsuccessful
