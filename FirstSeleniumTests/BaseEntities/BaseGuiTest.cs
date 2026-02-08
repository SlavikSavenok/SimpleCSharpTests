using FirstSeleniumTests.Configuration;
using FirstSeleniumTests.Pages;
using FirstSeleniumTests.Services;
using NUnit.Framework;
using OpenQA.Selenium;
using System.Threading;

namespace FirstSeleniumTests.Tests
{
    public class BaseGuiTest
    {
        protected IWebDriver Driver { get; private set; }
        protected string BaseUrl { get; } = ReadProperties.GetUrl();
        protected string Username { get; } = ReadProperties.Username();
        protected string Password { get; } = ReadProperties.Password();
        protected LoginPage LoginPage => new LoginPage(Driver);

        [SetUp]
        public void Setup()
        {
            var browserService = new BrowserService();
            Driver = browserService.GetDriver();
            Driver.Navigate().GoToUrl(BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            Driver?.Quit();
            Driver?.Dispose();
        }

        protected void Wait(int milliseconds)
        {
            Thread.Sleep(milliseconds);
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return Driver.FindElement(locator).Displayed;
            }
            catch
            {
                return false;
            }
        }
    }
}