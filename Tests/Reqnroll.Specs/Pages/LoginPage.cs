using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace Reqnroll.Specs.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        public void GoToLoginPage(string url)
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

        public void ClickSignIn()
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

        public void Login(string email, string password)
        {
            try
            {

                var activeModal = _wait.Until(d =>
                d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));

                var emailInput = activeModal.FindElement(By.Name("email"));
                var passwordInput = activeModal.FindElement(By.Name("password"));
                var loginButton = activeModal.FindElement(
                    By.XPath(".//button[normalize-space(.)='Login']"));

                emailInput.SendKeys(email);
                passwordInput.SendKeys(password);
                loginButton.Click();
               
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Login form element not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error during login.", ex);
            }
        }

        public void LoginWithRememberMe(string email, string password)
        {
            try
            {
                var emailInput = _wait.Until(d => d.FindElement(By.Name("email")));
                emailInput.Clear();
                emailInput.SendKeys(email);

                var passwordInput = _wait.Until(d => d.FindElement(By.Name("password")));
                passwordInput.Clear();
                passwordInput.SendKeys(password);

                // click the visible label instead of the hidden input
                //var rememberLabel = _wait.Until(
                //    d => d.FindElement(By.CssSelector("label[for='rememberDetails']")));
                //rememberLabel.Click();
                var rememberMe = _wait.Until(d => d.FindElement(By.Name("rememberDetails")));
                if (!rememberMe.Selected)
                    rememberMe.Click();


                var loginButton = _wait.Until(
                    d => d.FindElement(By.CssSelector("button.fluid.ui.teal.button")));
                loginButton.Click();
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Login with Remember Me element not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error during login with Remember Me.", ex);
            }
        }

        public void ClickForgotPassword()
        {
            try
            {
                // Click the link or button that opens the modal
                var forgotPassword = _wait.Until(
                    d => d.FindElement(By.LinkText("Forgot your password?"))
                );
                forgotPassword.Click();

                // Wait until the modal appears with SEND VERIFICATION EMAIL button
                _wait.Until(d =>
                    d.FindElement(By.CssSelector("div.fluid.ui.teal.button")).Displayed
                );
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Forgot Password link not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Forgot Password link.", ex);
            }
        }
    }
}