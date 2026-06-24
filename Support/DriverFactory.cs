using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using RESTfulBookerBDD.Config;

namespace RESTfulBookerBDD.Support
{
    public sealed class DriverFactory : IDisposable
    {
        public IWebDriver? Driver { get; private set; }

        public IWebDriver Create()
        {
            var options = new ChromeOptions();
            options.AddArguments(
                "--headless=new",
                "--window-size=1440,1000",
                "--disable-notifications");
            Driver = new ChromeDriver(options);
            return Driver;
        }

        public byte[] Screenshot() =>
            ((ITakesScreenshot)Driver!).GetScreenshot().AsByteArray;

        public void Dispose()
        {
            try { Driver?.Quit(); }
            finally
            {
                Driver?.Dispose();
                Driver = null;
            }
        }
    }
}