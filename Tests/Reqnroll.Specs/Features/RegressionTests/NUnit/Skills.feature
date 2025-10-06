Feature: Manage Skills
  A user can add, edit, or delete skills after logging in in a sequential flow.

  Background:
    Given I navigate to the login page
    And I login with email "subhavangalapudi@gmail.com" and password "Subha1982"
    And I am on the Home page
	And I click on the Skills tab

  # Step 1: Add first skill
  Scenario: Add a single skill
    When I click on the Add New button
    And I enter "Python" as the skill name and "Expert" as the skill level
    And I click on the Add button
    Then the skill "Python" with level "Expert" should be listed in my skills

  # Step 2: Add multiple skills
  Scenario Outline: Add multiple Skills
    When I click on the Add New button
    And I enter "<Skill>" as the skill name and "<Level>" as the skill level
    And I click on the Add button
    Then the skill "<Skill>" with level "<Level>" should be listed in my skills

    Examples:
      | Skill  | Level        |
      | Java   | Intermediate |
      | CSharp  | Beginner    |
      | JavaScript | Expert   |

  # Step 3: Edit multiple skills
  Scenario Outline: Edit multiple skills
    When user edits skill "<Skill>" and skill Level "<Level>"
    Then edited the skill "<Skill>" with level "<Level>" should be updated in my skills

    Examples:
      | Skill  | Level        |
      | Java   | Beginner     |
      | CSharp  | Expert       |
      | JavaScript | Intermediate |

  # Step 4: Delete multiple skills
  Scenario Outline: Delete multiple skills
    When user deletes the skill "<Skill>"
    Then the skill "<Skill>" with level "<Level>" should be listed in my skills

    Examples:
      | Skill  | Level        |
      | Java   | Beginner |


  # Step 5: Attempt to add a duplicate skill
  Scenario: Add duplicate skill
    When I click on the Add New button
    And I enter "Python" as the skill name and "Expert" as the skill level
    And I click on the Add button
    Then I should see an error message "already exist"

  # Step 6: Attempt to add a skill without name
  Scenario: Add skill with empty input
    When I click on the Add New button
    And I enter "" as the skill name and "Expert" as the skill level
    And I click on the Add button
    Then Adding without skill is unsuccessful
