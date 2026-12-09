
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using LoginKart.Tests.Utils;

namespace LoginKart.Tests.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver,
                   TimeSpan.FromSeconds(ConfigReader.Timeout));
    }

    protected IWebElement Find(By locator) =>
        Wait.Until(d => d.FindElement(locator));

    protected void Type(By locator, string text)
    {
        var el = Find(locator); el.Clear(); el.SendKeys(text);
    }

    protected void Click(By locator) => Find(locator).Click();
    protected string TextOf(By locator) => Find(locator).Text;
}