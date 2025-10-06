using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;

namespace Reqnroll.Specs.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            try
            {
                var options = new ChromeOptions();
                // Uncomment below for headless mode
                // options.AddArgument("--headless");
                options.AddArgument("--start-maximized");

                _driver = new ChromeDriver(options);
                _scenarioContext["WebDriver"] = _driver;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to initialize ChromeDriver in BeforeScenario.", ex);
            }
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                if (_scenarioContext.ContainsKey("WebDriver"))
                {
                    var driver = _scenarioContext["WebDriver"] as IWebDriver;
                    driver?.Quit();
                    driver?.Dispose();
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception, but do not rethrow to avoid masking test results
                System.Diagnostics.Debug.WriteLine("Error during WebDriver cleanup: " + ex);
            }
        }
    }
}
