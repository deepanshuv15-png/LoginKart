using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace LoginKart.Tests.Utils;

public static class DriverFactory
{
    public static IWebDriver Create()
    {
        var options = new ChromeOptions();
        if (Environment.GetEnvironmentVariable("CI") == "true")
            options.AddArgument("--headless=new");
        options.AddArgument("--start-maximized");

        var driver = new ChromeDriver(options);
        return driver;
    }
}