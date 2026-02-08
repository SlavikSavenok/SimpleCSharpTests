using FirstSeleniumTests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace FirstSeleniumTests.Tests
{
    [TestFixture]
    public class SauceDemoTests : BaseGuiTest
    {
        [Test]
        public void LoginTest()
        {
      
            LoginPage.Login(Username, Password);

            IWebElement logo = Driver.FindElement(By.ClassName("app_logo"));

            Assert.That(Driver.FindElement(By.ClassName("app_logo")).Text,
                Is.EqualTo("Swag Labs"));

           // Assert.That(Driver.Url, Does.Contain("inventory"));
        }

        [Test]
        public void WrongLoginTest()
        {           
            LoginPage.Login("test", "123");

            IWebElement error = LoginPage.GetErrorMessage();
            Assert.That(error.Text, Does.Contain("Epic sadface"));
        }
    }
}