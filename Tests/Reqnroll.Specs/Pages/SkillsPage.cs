using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Log;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;


namespace Reqnroll.Specs.Pages
{
    public class SkillsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Edit button (✏️ outline write icon)
        private IWebElement EditButton(string skill) =>
            _driver.FindElement(By.XPath($"//td[text()='{skill}']/following-sibling::td//i[contains(@class,'outline write icon')]"));

        // Delete button (❌ remove icon)
        private IWebElement DeleteButton(string skill) =>
            _driver.FindElement(By.XPath($"//td[text()='{skill}']/following-sibling::td//i[contains(@class,'remove icon')]"));


        public SkillsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // ---------------------------
        // Navigation
        // ---------------------------

        //public void GoToLoginPage(string url)
        //{
        //    try
        //    {
        //        _driver.Navigate().GoToUrl(url);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Failed to navigate to login page.", ex);
        //    }
        //}

        //public void ClickSignIn()
        //{
        //    try
        //    {
        //        var signIn = _wait.Until(d => d.FindElement(By.LinkText("Sign In")));
        //        signIn.Click();
        //        _wait.Until(d => d.FindElement(By.Name("email")).Displayed);
        //    }
        //    catch (NoSuchElementException ex)
        //    {
        //        throw new Exception("Sign In link not found.", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error clicking Sign In link.", ex);
        //    }
        //}

        //public void Login(string email, string password)
        //{
        //    try
        //    {

        //        var activeModal = _wait.Until(d =>
        //        d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));

        //        var emailInput = activeModal.FindElement(By.Name("email"));
        //        var passwordInput = activeModal.FindElement(By.Name("password"));
        //        var loginButton = activeModal.FindElement(
        //            By.XPath(".//button[normalize-space(.)='Login']"));

        //        emailInput.SendKeys(email);
        //        passwordInput.SendKeys(password);
        //        loginButton.Click();

        //    }
        //    catch (NoSuchElementException ex)
        //    {
        //        throw new Exception("Login form element not found.", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error during login.", ex);
        //    }
        //}

        //public bool IsLoggedIn()
        //{
        //    try
        //    {
        //        _wait.Until(d => d.FindElement(By.CssSelector("a[data-tab='second']"))); // Skills tab visible
        //        return true;
        //    }
        //    catch { return false; }
        //}

        //public void NavigateToProfilePage()
        //{
        //    _wait.Until(d => d.FindElement(By.LinkText("Profile"))).Click();
        //}

        //public void NavigateToSkillsTab()
        //{
        //    _wait.Until(d => d.FindElement(By.CssSelector("a[data-tab='second']"))).Click();
        //}

        public void NavigateToSkillsTab()
        {
            var skillsTab = _wait.Until(d => d.FindElement(By.CssSelector("a[data-tab='second']")));
            skillsTab.Click();

            // Wait until Skills tab is active
            _wait.Until(d => skillsTab.GetAttribute("class").Contains("active"));

            // Wait until Add New button in Skills tab is visible
            _wait.Until(d =>
                d.FindElement(By.XPath("//div[@data-tab='second']//div[text()='Add New' and contains(@class, 'button')]")).Displayed);
        }

        // ---------------------------
        // Skill Operations
        // ---------------------------

        public void ClickAddNew()
        {
            //try
            //{
            //    var addNewButton = _wait.Until(d =>
            //        d.FindElement(By.XPath("//div[text()='Add New' and contains(@class, 'button')]")));
            //    addNewButton.Click();
            //}
            //catch (NoSuchElementException ex)
            //{
            //    throw new Exception("Add New button not found.", ex);
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("Error clicking Add New button.", ex);
            //}
            try
            {
                var addNewButton = _wait.Until(d =>
                {
                    var btn = d.FindElement(By.XPath("//div[@data-tab='second']//div[text()='Add New' and contains(@class, 'button')]"));
                    return (btn.Displayed && btn.Enabled) ? btn : null;
                });

                addNewButton.Click();
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Add New button not found in Skills tab.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Add New button.", ex);
            }
        }


        public void EnterSkillAndLevel(string skill, string level, bool isUpdate=false)
        {
            var input = _driver.FindElement(By.XPath("//input[@placeholder='Add Skill']"));
            input.Clear();
            input.SendKeys(skill);

            var dropdown = _driver.FindElement(By.Name("level"));
            var options = dropdown.FindElements(By.TagName("option"));

            foreach (var option in options)
            {
                if (option.Text.Trim().Equals(level, StringComparison.OrdinalIgnoreCase))
                {
                    option.Click();
                    break;
                }
            }
            if (isUpdate)
            {
                ClickUpdate();
            }
        }

        public void ClickAdd()
        {
            var addButton = _driver.FindElement(By.XPath("//input[@type='button' and @value='Add']"));
            addButton.Click();
        }

        public bool IsSkillAndLevelListed(string skill, string level)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

                // Wait for the row that matches both language and level
                var row = wait.Until(driver =>
                {
                    return driver.FindElements(
                        By.XPath($"//table[@class='ui fixed table']//tr[td[text()='{skill}'] and td[text()='{level}']]")
                    ).FirstOrDefault();
                });

                return row != null; // ✅ True if found
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }


        public void SelectSkillLevel(string level)
        {
            var levelDropdown = _wait.Until(d => d.FindElement(By.Name("level")));
            var options = levelDropdown.FindElements(By.TagName("option"));
            foreach (var option in options)
            {
                if (option.Text.Equals(level, StringComparison.OrdinalIgnoreCase))
                {
                    option.Click();
                    return;
                }
            }
        }

        public void EditSkill(string oldSkill, string newLevel)
        {
            bool isUpdate = true;
            EditButton(oldSkill).Click();
            EnterSkillAndLevel(oldSkill, newLevel, isUpdate);
            //SelectSkillLevel(newLevel);
            //AddButton.Click();

        }

        public void ClickUpdate()
        {
            var updateButton = _driver.FindElement(By.XPath("//input[@type='button' and @value='Update']"));
            updateButton.Click();
        }

        public void DeleteSkill(string skill)
        {
            DeleteButton(skill).Click();

        }

        public bool IsSkillListed(string skill)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

                var row = wait.Until(driver =>
                {
                    return driver.FindElements(
                        By.XPath($"//table[@class='ui fixed table']//tr[td[text()='{skill}']]")
                    ).FirstOrDefault();
                });
                return row != null; // ✅ True if found
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsErrorMessageDisplayed(string message)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(1)); // short wait
                var element = wait.Until(driver =>
                {
                    var elements = driver.FindElements(By.CssSelector("div.ns-box-inner"));
                    return elements.FirstOrDefault(); // returns null until at least one is found
                });

                if (element == null)
                    return false;

                string data = element.Text.Trim();
                return data.Contains(message);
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
    }
}
