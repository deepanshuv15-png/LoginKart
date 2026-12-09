using OpenQA.Selenium;

namespace LoginKart.Tests.Pages;

public class ProductsPage : BasePage
{
    public ProductsPage(IWebDriver driver) : base(driver) { }

    private readonly By _title   = By.CssSelector(".title");
    private readonly By _menuBtn = By.Id("react-burger-menu-btn");
    private readonly By _logout  = By.Id("logout_sidebar_link");

    public bool IsLoaded() => TextOf(_title) == "Products";

    public void Logout()
    {
        Click(_menuBtn);
        Click(_logout);
    }
}