using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumDotnetAutomation.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement LoginLink=> driver.FindElement(By.LinkText("Login"));

        IWebElement UserName => driver.FindElement(By.Id("UserName"));
        IWebElement Password => driver.FindElement(By.Id("Password"));

        IWebElement LoginButton => driver.FindElement(By.CssSelector("input[type='submit']"));

        IWebElement ValidateUser=>driver.FindElement(By.LinkText("Hello admin!"));

        IWebElement LnkEmployeeDetails => driver.FindElement(By.LinkText("Employee Details"));

        IWebElement LnkLogout => driver.FindElement(By.LinkText("Logout"));

        IWebElement LnkManageUsers=> driver.FindElement(By.LinkText("Manage Users"));



        public void ClickLoginLink()
        {
            LoginLink.Click();
        }
        public void Login(string username,string password)
        {
            UserName.SendKeys(username);
            Password.SendKeys(password);
            LoginButton.Submit();

        }

        public Boolean IsLoggedIn()
        {
           return ValidateUser.Displayed;
        }

    }
}
