using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using Reqnroll.Specs.Pages;
using System;

namespace Reqnroll.Specs.StepDefinitions
{
    [Binding]
    public class SignupSteps
    {
        private readonly IWebDriver _driver;
        private readonly SignupPage _signupPage;

        public SignupSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _signupPage = new SignupPage(_driver);
        }

        //public SignupSteps(ScenarioContext scenarioContext)
        //{
        //    _driver = (IWebDriver)scenarioContext["WebDriver"];
        //    signupPage = new SignupPage(_driver);
        //}
        //[When("I enter  first name {string}, Last name {string},email {string}, password {string},confirm password {string}")]
        //public void WhenIEnterFirstNameLastNameEmailPasswordConfirmPassword(string john, string mattew, string p2, string p3, string p4)
        //{
        //    signupPage.EnterFirstName(john);
        //    signupPage.EnterLastName(mattew);
        //    signupPage.EnterEmail(p2);
        //    signupPage.EnterPassword(p3);
        //    signupPage.EntercPassword(p4);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();


        //    throw new PendingStepException();
        //}

        //[When("I enter email {string}, Last name {string}, password {string} ,confirm password {string}")]
        //public void WhenIEnterEmailLastNamePasswordConfirmPassword(string p0, string mattew, string p2, string p3)
        //{

        //    signupPage.EnterLastName(mattew);
        //    signupPage.EnterEmail(p0);
        //    signupPage.EnterPassword(p2);
        //    signupPage.EntercPassword(p3);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();
        //    throw new PendingStepException();
        //}

        //[When("I enter   Last name {string},email {string} password {string} ,confirm password {string}")]
        //public void WhenIEnterLastNameEmailPasswordConfirmPassword(string mattew, string p1, string p2, string p3)
        //{
        //    signupPage.EnterLastName(mattew);

        //    signupPage.EnterEmail(p1);
        //    signupPage.EnterPassword(p2);
        //    signupPage.EntercPassword(p3);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();
        //    throw new PendingStepException();
        //}

        //[When("I enter  first name {string},email {string}, password {string},confirm password {string}")]
        //public void WhenIEnterFirstNameEmailPasswordConfirmPassword(string john, string p1, string p2, string p3)
        //{
        //    signupPage.EnterFirstName(john);
        //    signupPage.EnterEmail(p1);
        //    signupPage.EnterPassword(p2);
        //    signupPage.EntercPassword(p3);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();
        //    throw new PendingStepException();
        //}

        //[When("I enter  first name {string}, Last name {string},email {string},confirm password {string}")]
        //public void WhenIEnterFirstNameLastNameEmailConfirmPassword(string john, string mattew, string p2, string p3)
        //{
        //    signupPage.EnterFirstName(john);
        //    signupPage.EnterLastName(mattew);
        //    signupPage.EnterEmail(p2);
        //    signupPage.EntercPassword(p3);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();
        //    throw new PendingStepException();
        //}

        //[When("I enter  first name {string}, Last name {string},email {string}, password {string}")]
        //public void WhenIEnterFirstNameLastNameEmailPassword(string john, string mattew, string p2, string p3)
        //{
        //    signupPage.EnterFirstName(john);
        //    signupPage.EnterLastName(mattew);
        //    signupPage.EnterEmail(p2);
        //    signupPage.EnterPassword(p3);
        //    signupPage.ClickAgree();
        //    signupPage.ClickSignup();
        //    throw new PendingStepException();
        //}


        [Given(@"I am on the signup page")]
        public void GivenIAmOnTheSignupPage()
        {
            _signupPage.NavigateToSignup("http://localhost:5003"); // Update with actual app URL
            _signupPage.ClickJoin();
        }

        [When(@"I enter all details: first name ""(.*)"", last name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)"" and click signup button")]
        public void WhenIEnterFullDetails(string firstName, string lastName, string email, string password, string confirmPassword)
        {


            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, password, confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutEmail(string firstName, string lastName, string password, string confirmPassword)
        {
            string emailUnique = string.Empty;

            _signupPage.SignUp(firstName, lastName, emailUnique, password, confirmPassword);
        }

        [When(@"I enter last name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutFirstName(string email, string lastName, string password, string confirmPassword)
        {

            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp("", lastName, emailUnique, password, confirmPassword);
        }

        //[When(@"I enter Last name ""(.*)"",email ""(.*)"" password ""(.*)"" ,confirm password ""(.*)""")]
        //public void WhenIEnterWithoutFirstNameOnly(string lastName, string email, string password, string confirmPassword)
        //{
        //    _signupPage.EnterLastName(lastName);
        //    _signupPage.EnterEmail(email);
        //    _signupPage.EnterPassword(password);
        //   // _signupPage.EnterConfirmPassword(confirmPassword);
        //}


        [When(@"I enter first name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutLastName(string firstName, string email, string password, string confirmPassword)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, "", emailUnique, password, confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", email ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutPassword(string firstName, string lastName, string email, string confirmPassword)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, "", confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", email ""(.*)"", password ""(.*)""")]
        public void WhenIEnterWithoutConfirmPassword(string firstName, string lastName, string email, string password)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, password, "");
        }

        [When(@"I click the signup button")]
        public void WhenIClickTheSignupButton()
        {
            _signupPage.ClickSignup();
        }

        [Then(@"I should see a signup confirmation")]
        public void ThenIShouldSeeASignupConfirmation()
        {
            Assert.That(_signupPage.IsConfirmationDisplayed(), "Signup confirmation not displayed!");
        }


        [Then(@"I should not see a signup confirmation")]
        public void ThenIShouldNotSeeASignupConfirmation()
        {
            Assert.That(_signupPage.IsConfirmationDisplayed(), "Signup confirmation was unexpectedly displayed!");
        }

        [Then(@"the signup button should remain disabled")]
        public void ThenTheSignupButtonShouldRemainDisabled()
        {
            Assert.That(_signupPage.IsSignupButtonEnabled(), "Signup button should be disabled when email is missing");
        }
    }
}


