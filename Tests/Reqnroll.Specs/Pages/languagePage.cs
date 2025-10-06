using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Log;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
namespace Reqnroll.Specs.Pages
{
    public class LanguagePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        public LanguagePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        // Locators (update IDs/XPaths based on your app)
        private IWebElement AddNewButton => _driver.FindElement(By.Id("addNewLanguageBtn"));
        private IWebElement LanguageNameField => _driver.FindElement(By.Id("languageName"));
        private IWebElement LanguageLevelDropdown => _driver.FindElement(By.Id("languageLevel"));
        private IWebElement AddButton => _driver.FindElement(By.Id("saveLanguageBtn"));
        private IWebElement SuccessMessage => _driver.FindElement(By.Id("successMsg"));
        private IWebElement ErrorMessage => _driver.FindElement(By.Id("errorMsg"));
        // Generic locator for dynamic language row in the list
        private IWebElement LanguageRow(string language) =>
            _driver.FindElement(By.XPath($"//td[text()='{language}']"));



        // Edit button (✏️ outline write icon)
        private IWebElement EditButton(string language) =>
            _driver.FindElement(By.XPath($"//td[text()='{language}']/following-sibling::td//i[contains(@class,'outline write icon')]"));

        // Delete button (❌ remove icon)
        private IWebElement DeleteButton(string language) =>
            _driver.FindElement(By.XPath($"//td[text()='{language}']/following-sibling::td//i[contains(@class,'remove icon')]"));


        public void EnterLanguageName(string language, string level, bool isUpdate=false)
        {
            var input = _driver.FindElement(By.XPath("//input[@placeholder='Add Language']"));
            input.Clear();
            input.SendKeys(language);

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

        public void ClickAddNew()
        {
            try
            {
                var addNewButton = _wait.Until(d =>
                    d.FindElement(By.XPath("//div[text()='Add New' and contains(@class, 'button')]")));
                addNewButton.Click();
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Add New button not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Add New button.", ex);
            }
        }

        public bool IsAddLanguageFormVisible()
        {
            try
            {
                var input = _wait.Until(d => d.FindElement(By.XPath("//input[@placeholder='Add Language']")));
                var dropdown = _driver.FindElement(By.Name("level"));
                var addBtn = _driver.FindElement(By.XPath("//input[@value='Add']"));
                var cancelBtn = _driver.FindElement(By.XPath("//input[@value='Cancel']"));

                return input.Displayed && dropdown.Displayed && addBtn.Displayed && cancelBtn.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }



        public void SelectLanguageLevel(string level)
        {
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
        }

        public void ClickAdd()
        {
            var addButton = _driver.FindElement(By.XPath("//input[@type='button' and @value='Add']"));
            addButton.Click();
        }

        public void ClickUpdate()
        {
            var updateButton = _driver.FindElement(By.XPath("//input[@type='button' and @value='Update']"));
            updateButton.Click();
        }

        public bool IsSuccessMessageDisplayed(string message)
        {

            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(2)); // short wait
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


        public bool IsLanguageAdded(string language, string level)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

                // Wait for the row that matches both language and level
                var row = wait.Until(driver =>
                {
                    return driver.FindElements(
                        By.XPath($"//table[@class='ui fixed table']//tr[td[text()='{language}'] and td[text()='{level}']]")
                    ).FirstOrDefault();
                });

                return row != null; // ✅ True if found
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsLanguageListed(string language, string level)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                // Wait for the row that matches both language and level
                var row = wait.Until(driver =>
                {
                    return driver.FindElements(
                        By.XPath($"//table[@class='ui fixed table']//tr[td[text()='{language}'] and td[text()='{level}']]")
                    ).FirstOrDefault();
                });
                return row != null; // ✅ True if found
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsLanguageListed(string language)
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
                // Wait for the row that contains the language in the first column (or any column)
                var row = wait.Until(driver =>
                {
                    return driver.FindElements(
                        By.XPath($"//table[@class='ui fixed table']//tr[td[text()='{language}']]")
                    ).FirstOrDefault();
                });
                return row != null; // ✅ True if found
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }


        public void EditLanguage(string oldLanguage, string newLevel)
        {
            bool isUpdate = true;
            EditButton(oldLanguage).Click();
            EnterLanguageName(oldLanguage, newLevel, isUpdate);
        }

        public void DeleteLanguage(string language)
        {
            DeleteButton(language).Click();
            
        }

    }

}

 
