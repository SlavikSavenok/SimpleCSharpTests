using System;

namespace FirstSeleniumTests.Configuration
{
    public static class ReadProperties
    {
        public static string GetUrl() => "https://www.saucedemo.com/";
        public static string BrowserName() => "chrome";
        public static string Username() => "standard_user";
        public static string Password() => "secret_sauce";
        public static bool IsHeadless() => false;
        public static int Timeout() => 30;
    }
}

