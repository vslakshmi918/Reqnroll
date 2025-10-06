

using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Log;
using OpenQA.Selenium.Support.UI;
using Reqnroll.Specs.Pages;
using System;

namespace Reqnroll.Specs.StepDefinitions
{
    [Binding, Scope(Feature = "Manage Languages")]
    public class LanguageSteps
    {
        private readonly IWebDriver _driver;
        private readonly LanguagePage _languagePage;
        private readonly LoginPage _loginPage;

        public LanguageSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _languagePage = new LanguagePage(_driver);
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
        #endregion

        #region Add Language Steps
        [When(@"I click on the Add New button")]
        public void WhenIClickOnTheAddNewButton()
        {
            _languagePage.ClickAddNew();
        }

        [Then(@"I should see the Add Language form")]
        public void ThenIShouldSeeTheAddLanguageForm()
        {
            Assert.That(_languagePage.IsAddLanguageFormVisible(), Is.True, "Add Language form is not visible.");
        }

        [When(@"I enter ""(.*)"" as the language name and ""(.*)"" as the language level")]
        public void WhenIEnterAsTheLanguageName(string language, string level)
        {
            _languagePage.EnterLanguageName(language, level);
           // _languagePage.SelectLanguageLevel(level);
        }

        [When(@"I click ""(.*)"" as the language level")]
        public void WhenIClickAsTheLanguageLevel(string level)
        {
            _languagePage.SelectLanguageLevel(level);
        }

        [When(@"I click on the Add button")]
        public void WhenIClickOnTheAddButton()
        {
            _languagePage.ClickAdd();
        }

        [Then(@"the language ""(.*)"" with level ""(.*)"" should be listed in my languages")]
        public void ThenTheLanguageShouldBeListed(string language, string level)
        {
            var isListed = _languagePage.IsLanguageAdded(language, level);
            Assert.That(isListed, $"The language '{language}' with level '{level}' was not added to the list");
        }
        #endregion

        #region Edit Language Steps
        [When(@"user edits Language ""(.*)"" and Language Level ""(.*)""")]
        public void WhenUserEditsLanguageAndLevel(string language, string level)
        {
            _languagePage.EditLanguage(language, level);
        }

        [Then(@"edited language ""(.*)"" with level ""(.*)"" should be updated in my languages")]
        public void ThenEditedTheLanguageShouldBeEdited(string language, string level)
        {
            Assert.That(_languagePage.IsLanguageAdded(language, level),
                $"The language '{language}' with level '{level}' was not updated correctly");
        }

        [Then(@"the language ""(.*)"" with level ""(.*)"" should be updated in my languages")]
        public void ThenTheLanguageShouldBeEdited(string language, string level)
        {
            Assert.That(_languagePage.IsLanguageAdded(language, level),
                $"The language '{language}' with level '{level}' was not updated correctly");
        }
        #endregion

        #region Delete Language Steps
        [When(@"user deletes the Language ""(.*)""")]
        public void WhenUserDeletesTheLanguage(string language)
        {
            _languagePage.DeleteLanguage(language);
        }

        [Then(@"the language ""(.*)"" with level ""(.*)"" should be deleted from my languages")]
        public void ThenTheLanguageShouldBeDeleted(string language, string level)
        {
            Assert.That(!_languagePage.IsLanguageListed(language, level),
                $"The language '{language}' was not deleted from the list");
        }
        #endregion

        #region Duplicate / Empty Add Steps
        [Then(@"I should see an error message ""(.*)""")]
        public void ThenIShouldSeeAnErrorMessage(string message)
        {
            Assert.That(_languagePage.IsErrorMessageDisplayed(message),
                $"Expected error message '{message}' was not displayed");
        }

        [Then(@"Adding without language is unsuccessful")]
        public void ThenAddingWithoutLanguageIsUnsuccessful()
        {
            Assert.That(_languagePage.IsErrorMessageDisplayed("Please enter language"),
                "Expected error for empty language input was not displayed");
        }
        #endregion
    }
}

