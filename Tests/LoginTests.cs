using NUnit.Framework;
using LoginKart.Tests.Pages;

namespace LoginKart.Tests.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [Test]
    public void Valid_Login_Opens_Products()
    {
        var login = new LoginPage(Driver);
        login.Open();
      login.LoginAs("standard_user", "secret_sauce");

        var products = new ProductsPage(Driver);
        Assert.That(products.IsLoaded(), Is.True,
                    "Products page khulna chahiye tha");
    }

    [Test]
    public void Wrong_Password_Shows_Error()
    {
        var login = new LoginPage(Driver);
        login.Open();
        login.LoginAs("standard_user", "GALAT_PASS");

        Assert.That(login.ErrorMessage(),
                    Does.Contain("Username and password do not match"));
    }

    [Test]
    public void Empty_Fields_Shows_Error()
    {
        var login = new LoginPage(Driver);
        login.Open();
        login.LoginAs("", "");
        Assert.That(login.ErrorMessage(), Does.Contain("Username is required"));
    }

    [Test]
    public void Locked_User_Is_Blocked()
    {
        var login = new LoginPage(Driver);
        login.Open();
        login.LoginAs("locked_out_user", "secret_sauce");
        Assert.That(login.ErrorMessage(), Does.Contain("locked out"));
    }

    [Test]
    public void User_Can_Logout()
    {
        var login = new LoginPage(Driver);
        login.Open();
        login.LoginAs("standard_user", "secret_sauce");

        var products = new ProductsPage(Driver);
        products.Logout();
        Assert.That(Driver.Url, Does.Contain("saucedemo.com/"));
    }
}