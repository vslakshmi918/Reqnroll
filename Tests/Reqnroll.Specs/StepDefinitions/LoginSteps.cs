using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using Reqnroll.Specs.Pages;
using System;

namespace Reqnroll.Specs.StepDefinitions
{
    [Binding, Scope(Feature = "Login")]
    public class LoginSteps
    {
        private readonly IWebDriver _driver;
        private readonly LoginPage _loginPage;

        public LoginSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _loginPage = new LoginPage(_driver);
        }

        [Given(@"I navigate to the login page")]
        public void GivenINavigateToTheLoginPage()
        {
            _loginPage.GoToLoginPage("http://localhost:5003"); // Update with actual app URL
            _loginPage.ClickSignIn();
        }

        // Normal login (email + password)
        [When(@"^I login with email ""([^""]*)"" and password ""([^""]*)""$")]
        public void WhenILoginWithEmailAndPassword(string email, string password)
        {
            _loginPage.Login(email, password);
        }

        // Login with only email (no password)
        [When(@"^I login with only email ""([^""]*)""$")]
        public void WhenILoginWithOnlyEmail(string email)
        {
            _loginPage.Login(email, "");
        }

        // Login with only password (no email)
        [When(@"^I login with only password ""([^""]*)""$")]
        public void WhenILoginWithOnlyPassword(string password)
        {
            _loginPage.Login("", password);
        }

        [When(@"I enter email and password and click the rememberMe button")]
        public void WhenIEnterEmailAndPasswordAndClickTheRememberMeButton()
        {
            _loginPage.LoginWithRememberMe("subhavangalapudi@gmail.com", "Subha1982");
        }

        [When(@"I click the ForgotPassword link")]
        public void WhenIClickTheForgotPasswordLink()
        {
            _loginPage.ClickForgotPassword();
        }

        [Then(@"I should be logged in successfully")]
        public void ThenIShouldBeLoggedInSuccessfully()
        {
            //var dashboardTitle = _driver.FindElement(By.CssSelector("h1.dashboard"));
            //Assert.That(dashboardTitle.Text, Does.Contain("Dashboard"), "Dashboard not visible");


            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(
                d => d.Url.Contains("/Account/Profile")
            );

            Assert.That(_driver.Url, Does.Contain("/Account/Profile"), "login failed - not on Dashboard");
        }

        [Then(@"I should not be logged in successfully")]
        public void ThenIShouldNotBeLoggedInSuccessfully()
        {
            var errorMessage = _driver.FindElement(By.CssSelector(".error")).Text;
            Assert.That(errorMessage, Is.Not.Empty, "Error message not shown");
        }

        //[Then(@"I should not be logged in successfully, a message should display")]
        //public void ThenIShouldNotBeLoggedInSuccessfullyAMessageShouldDisplay()
        //{
        //    var errorMessage = _driver.FindElement(By.CssSelector(".error")).Text;
        //    Assert.That(errorMessage, Does.Contain("Invalid"), "Expected error message not displayed");
        //}

        [Then(@"I should not be logged in successfully, a message should display")]
        public void ThenIShouldNotBeLoggedInSuccessfullyAMessageShouldDisplay()
        {
            // Wait for the red validation prompt to appear
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            var errorDiv = wait.Until(d => d.FindElement(
                By.CssSelector("div.ui.basic.red.pointing.prompt.label.transition.visible")));

            var errorMessage = errorDiv.Text;

            Assert.That(errorMessage, Does.Contain("valid email").Or.Contain("Password must"),
                $"Expected email error message not displayed. Actual: {errorMessage}");
        }

        [Then(@"I should be checked in successfully")]
        public void ThenIShouldBeCheckedInSuccessfully()
        {
            // assert based on dashboard element instead of URL
            //var dashboardTitle = _driver.FindElement(By.CssSelector("h1.dashboard"));
            //Assert.That(dashboardTitle.Text, Does.Contain("Dashboard"), "Remember Me login failed");

            new WebDriverWait(_driver, TimeSpan.FromSeconds(15)).Until(
                d => d.Url.Contains("/Account/Profile")
            );

            Assert.That(_driver.Url, Does.Contain("/Account/Profile"), "Remember Me login failed - not on Dashboard");

        }

        [Then(@"I should be navigated to the send verification Email page")]
        public void ThenIShouldBeNavigatedToTheSendVerificationEmailPage()
        {
            // Verify that the modal is open by checking the SEND VERIFICATION EMAIL button
            var sendVerification = _driver.FindElement(
                By.CssSelector("div.fluid.ui.teal.button")
            );
            Assert.That(sendVerification.Text, Does.Contain("SEND VERIFICATION EMAIL"),
                "Forgot Password modal not opened");
        }
    }
}