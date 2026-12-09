using OpenQA.Selenium;
using LoginKart.Tests.Utils;

namespace LoginKart.Tests.Pages;

public class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver) : base(driver) { }

    private readonly By _username = By.Id("user-name");
    private readonly By _password = By.Id("password");
    private readonly By _loginBtn = By.Id("login-button");
    private readonly By _error    = By.CssSelector("[data-test='error']");

    public void Open() => Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);

    public void LoginAs(string user, string pass)
    {
        Type(_username, user);
        Type(_password, pass);
        Click(_loginBtn);
    }

    public string ErrorMessage() => TextOf(_error);
}