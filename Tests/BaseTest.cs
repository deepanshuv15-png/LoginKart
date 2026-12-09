using NUnit.Framework;     
using OpenQA.Selenium;
using LoginKart.Tests.Utils;

namespace LoginKart.Tests.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    [SetUp]
    public void Setup() => Driver = DriverFactory.Create();

    [TearDown]
    public void Teardown() => Driver?.Dispose();
}