using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumDotnetAutomation.Pages;

namespace SeleniumDotnetAutomation
{
    public class DataDrivenTesting
    {

        IWebDriver driver; // CA1859: Use ChromeDriver for improved performance       

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http://eaapp.somee.com/");
            driver.Manage().Window.Maximize();
        }

        [Test]
        [Category("ddt")]
        [TestCaseSource(nameof(Login))]
        public void NavigatetoEaaAPP(LoginModel loginModel) //Using PageObjectModel
        {
            //arrange
            LoginPage loginPage = new LoginPage(driver);
            //Action
            loginPage.ClickLoginLink();
            loginPage.Login(loginModel.UserName, loginModel.Password);
            Thread.Sleep(2000); // CA1303: Use Task.Delay instead of Thread.Sleep for better performance
            //Assert
            var getLoggedI = loginPage.IsLoggedIn();
            Assert.IsTrue(getLoggedI);
        }

        public static IEnumerable<LoginModel> Login()
        {
            yield return new LoginModel
            {
                UserName = "admin",
                Password = "password"
            };
        }

        [TearDown]
        public void TearDown()
        {
            driver.Close(); // NUnit1032: Dispose driver in TearDown
        }
    }
}
