using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Log;
using OpenQA.Selenium.Support.UI;
using Reqnroll.Specs.Pages;
using System;

namespace Reqnroll.Specs.StepDefinitions
{
    [Binding, Scope(Feature = "Manage Skills")]
    public class SkillsSteps
    {
        private readonly IWebDriver _driver;
        private readonly SkillsPage _skillPage;
        private readonly LoginPage _loginPage;

        public SkillsSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _skillPage = new SkillsPage(_driver);
            _loginPage = new LoginPage(_driver);
        }

        #region Login Steps
        [Given(@"I navigate to the login page")]
        public void GivenINavigateToTheLoginPage()
        {
            _loginPage.GoToLoginPage("http://localhost:5003"); // Update with actual app URL
            _loginPage.ClickSignIn();
        }

        [Given(@"I login with email ""([^""]*)"" and password ""([^""]*)""")]
        public void GivenILoginWithEmailAndPassword(string email, string password)
        {
            _loginPage.Login(email, password);
        }

        [Given(@"I am on the Home page")]
        public void GivenIAmOnTheHomePage()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(d => d.Url.Contains("/Account/Profile"));
            Assert.That(_driver.Url, Does.Contain("/Account/Profile"), "Login failed - not on Dashboard");
        }

        [Given(@"I click on the Skills tab")]
        public void GivenIClickOnTheSkillsTab()
        {
            _skillPage.NavigateToSkillsTab();
        }
        #endregion

        #region Add Skill Steps
        [When(@"I click on the Add New button")]
        public void WhenIClickOnTheAddNewButton()
        {
            _skillPage.ClickAddNew();
        }

        [When(@"I enter ""(.*)"" as the skill name and ""(.*)"" as the skill level")]
        public void WhenIEnterAsTheSkillName(string skill, string level)
        {
            _skillPage.EnterSkillAndLevel(skill, level);
            // _languagePage.SelectLanguageLevel(level);
        }

        [When(@"I click on the Add button")]
        public void WhenIClickOnTheAddButton()
        {
            _skillPage.ClickAdd();
        }

        [Then(@"the skill ""(.*)"" with level ""(.*)"" should be listed in my skills")]
        public void ThenTheSkillShouldBeListed(string skill, string level)
        {
            var isListed = _skillPage.IsSkillAndLevelListed(skill, level);
            Assert.That(isListed, $"The skill '{skill}' with level '{level}' was not added to the list");
        }
        #endregion

        #region Edit Skill Steps
        [When(@"user edits skill ""(.*)"" and skill Level ""(.*)""")]
        public void WhenUserEditsSkillAndLevel(string skill, string level)
        {
            _skillPage.EditSkill(skill, level);
        }

        [Then(@"edited the skill ""(.*)"" with level ""(.*)"" should be updated in my skills")]
        public void ThenEditedTheSkillShouldBeEdited(string skill, string level)
        {
            Assert.That(_skillPage.IsSkillAndLevelListed(skill, level),
                $"The skill '{skill}' with level '{level}' was not updated correctly");
        }

        [Then(@"the skill ""(.*)"" with level ""(.*)"" should be updated in my skills")]
        public void ThenTheSkillShouldBeEdited(string skill, string level)
        {
            Assert.That(_skillPage.IsSkillAndLevelListed(skill, level),
                $"The skill '{skill}' with level '{level}' was not updated correctly");
        }
        #endregion

        #region Delete Skill Steps
        [When(@"user deletes the skill ""(.*)""")]
        public void WhenUserDeletesTheSkill(string skill)
        {
            _skillPage.DeleteSkill(skill);
        }

        [Then(@"the skill ""(.*)"" with level ""(.*)"" should be updated in my skills")]
        public void ThenTheSkillShouldBeDeleted(string skill, string level)
        {
            Assert.That(!_skillPage.IsSkillAndLevelListed(skill, level),
                $"The language '{skill}' was not deleted from the list");
        }
        #endregion

        #region Duplicate / Empty Add Steps
        [Then(@"I should see an error message ""(.*)""")]
        public void ThenIShouldSeeAnErrorMessage(string message)
        {
            Assert.That(_skillPage.IsErrorMessageDisplayed(message),
                $"Expected error message '{message}' was not displayed");
        }

        [Then(@"Adding without skill is unsuccessful")]
        public void ThenAddingWithoutSkillIsUnsuccessful()
        {
            Assert.That(_skillPage.IsErrorMessageDisplayed("Please enter skill"),
                "Expected error for empty skill input was not displayed");
        }
        #endregion
    }
}