using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;


namespace Reqnroll.Specs.Pages

{
    public class SignupPage
    {
        private IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public SignupPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }
        private IWebElement Joinbutton=> _driver.FindElement(By.XPath("//*[@id=\"home\"]/div/div/div[1]/div/button"));
        private IWebElement FirstName => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[1]/input"));
        private IWebElement LastName => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[2]/input"));
        private IWebElement Email => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[3]/input"));
        private IWebElement Password => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[4]/input"));
        private IWebElement ConfirmPassword => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[5]/input"));
        private IWebElement AgreeTerms => _driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/div[6]/div/div/input"));
        private IWebElement SignupButton => _driver.FindElement(By.XPath("//*[@id=\"submit-btn\"]"));

        public void NavigateToSignup(string url)
        {
            try
            {
                _driver.Navigate().GoToUrl(url);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to navigate to login page.", ex);
            }
        }

        public void SignUp(string firstName, string lastName, string email, string password, string confirmPassword)
        {
            try
            {
                // Wait for the active modal to appear
                var activeModal = _wait.Until(d =>
                    d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));

                // Locate all the input fields
                var firstNameInput = activeModal.FindElement(By.Name("firstName"));
                var lastNameInput = activeModal.FindElement(By.Name("lastName"));
                var emailInput = activeModal.FindElement(By.Name("email"));
                var passwordInput = activeModal.FindElement(By.Name("password"));
                var confirmPasswordInput = activeModal.FindElement(By.Name("confirmPassword"));
                var terms = _wait.Until(d => d.FindElement(By.Name("terms")));


                // Fill the form
                firstNameInput.Clear();
                firstNameInput.SendKeys(firstName);

                lastNameInput.Clear();
                lastNameInput.SendKeys(lastName);

                emailInput.Clear();
                emailInput.SendKeys(email);

                passwordInput.Clear();
                passwordInput.SendKeys(password);

                confirmPasswordInput.Clear();
                confirmPasswordInput.SendKeys(confirmPassword); // Now accepts separate input

                if (!terms.Selected)
                    terms.Click();

                // Click the Join button (which is a <div> with an ID)
                var joinButton = activeModal.FindElement(By.Id("submit-btn"));
                joinButton.Click();
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Sign-up form element not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error during sign-up.", ex);
            }
        }




        public void EnterFirstName(string name)
        {
            FirstName.SendKeys(name);
        }
        public void EnterLastName(string name)
        {
            LastName.SendKeys(name);
        }
        public void EnterEmail(string email)
        {
            Email.SendKeys(email);
        }

        public void EnterPassword(string password)
        {
            Password.SendKeys(password);
        }
        public void EntercPassword(string password)
        {
           ConfirmPassword.SendKeys(password);
        }

        public void ClickAgree()
        {
            AgreeTerms.Click();
        }

        public void ClickJoin()
        {
            try
            {
                // Locate the Join button (not a link)
                var join = _wait.Until(d => d.FindElement(By.XPath("//button[text()='Join']")));
                join.Click();

                // Wait until email input is visible (assuming sign-up form appears)
                _wait.Until(d => d.FindElement(By.Name("email")).Displayed);
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Join button not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Join button.", ex);
            }
        }


        public void ClickSignup()
        {


            try
            {
                var signIn = _wait.Until(d => d.FindElement(By.LinkText("Sign In")));
                signIn.Click();
                _wait.Until(d => d.FindElement(By.Name("email")).Displayed);
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Sign In link not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Sign In link.", ex);
            }

            
        }

        public bool IsConfirmationDisplayed()
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5)); // short wait
                var element = wait.Until(driver =>
                {
                    var elements = driver.FindElements(By.CssSelector("div.ns-box-inner"));
                    return elements.FirstOrDefault(); // returns null until at least one is found
                });

                if (element == null)
                    return false;

                string data = element.Text.Trim();
                if(data != null)
                {
                    return true;
                }
                else
                {
                                       return false;
                }
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Toast did not appear in time.");
                return false;
            }
            catch (StaleElementReferenceException)
            {
                Console.WriteLine("Toast disappeared before reading text.");
                return false;
            }
        }

        public bool IsSignupButtonEnabled()
        {
            // Wait for the active modal to appear
            var activeModal = _wait.Until(d =>
                d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));


            // Click the Join button (which is a <div> with an ID)
            var joinButton = activeModal.FindElement(By.Id("submit-btn"));


            return joinButton.Enabled; // Will return false if disabled
        }
    }
}
