using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using FirstSeleniumTests.Configuration;

namespace FirstSeleniumTests.Services
{
    public class BrowserService
    {
        private IWebDriver _driver;

        public BrowserService()
        {
            
            switch (ReadProperties.BrowserName().ToLower())
            {
                case "chrome":
                    _driver = new ChromeDriver(GetChromeOptions());
                    break;

                case "firefox":
                    _driver = new FirefoxDriver(GetFirefoxOptions());
                    break;

                default:
                    Console.WriteLine($"Browser {ReadProperties.BrowserName()} not supported");
                    throw new NotSupportedException($"Browser {ReadProperties.BrowserName()} not supported");
            }

            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ReadProperties.Timeout());
        }

        public IWebDriver GetDriver()
        {
            return _driver;
        }

        private ChromeOptions GetChromeOptions()
        {
            var options = new ChromeOptions();
            options.AddArguments("--disable-gpu");
            options.AddArguments("--ignore-certificate-errors");
            options.AddArguments("--start-maximized");
            options.AddArguments("--incognito");

        
            if (ReadProperties.IsHeadless())
            {
                options.AddArguments("--headless");
            }

            return options;
        }

        private FirefoxOptions GetFirefoxOptions()
        {
            var options = new FirefoxOptions();

            if (ReadProperties.IsHeadless())
            {
                options.AddArguments("--headless");
            }

            return options;
        }
    }
}