using OpenQA.Selenium;

namespace FirstSeleniumTests.Pages
{
    public class LoginPage
    {
        private IWebDriver _driver;
        private By _usernameField = By.Id("user-name");
        private By _passwordField = By.Id("password");
        private By _loginButton = By.Id("login-button");
        private By _errorMessage = By.CssSelector("[data-test='error']"); 

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void EnterUsername(string username)
        {
            _driver.FindElement(_usernameField).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            _driver.FindElement(_passwordField).SendKeys(password);
        }

        public void ClickLogin()
        {
            _driver.FindElement(_loginButton).Click();
        }

        public IWebElement GetErrorMessage()
        {
            return _driver.FindElement(_errorMessage);
        }

        public bool IsErrorMessageDisplayed()
        {
            try
            {
                return _driver.FindElement(_errorMessage).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }
    } 
}