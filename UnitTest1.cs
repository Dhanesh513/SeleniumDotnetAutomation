using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumDotnetAutomation.Pages;

namespace SeleniumDotnetAutomation
{
    [TestFixture("admin", "password")]
    public class Tests
    {
        ChromeDriver driver; // CA1859: Use ChromeDriver for improved performance
        private string Username;
        private string Password;

        public Tests(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();

            driver.Manage().Window.Maximize();
        }


        public void NavigatetoGoogle()
        {
            driver.Navigate().GoToUrl("https://www.google.com/");
            IWebElement webelement = driver.FindElement(By.Name("q"));
            webelement.SendKeys("Selenium WebDriver");
            webelement.SendKeys(Keys.Enter);
            Thread.Sleep(2000); // CA1303: Use Task.Delay instead of Thread.Sleep for better performance
            //driver.Close();
        }
        [Test]
        [Category("smoke")]
        public void NavigatetoEaaAPP() //Using PageObjectModel
        {
            driver.Navigate().GoToUrl("http://eaapp.somee.com/");
            LoginPage loginPage = new LoginPage(driver);
            loginPage.ClickLoginLink();
            loginPage.Login(Username, Password);
            Thread.Sleep(2000); // CA1303: Use Task.Delay instead of Thread.Sleep for better performance
        }

        [TearDown]
        public void TearDown()
        {
            driver.Close(); // NUnit1032: Dispose driver in TearDown
        }
    }
}