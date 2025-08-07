using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium.Chrome;
using SeleniumDotnetAutomation.Pages;
//using SeleniumDotnetAutomation.Utility; // Add this using

namespace SeleniumDotnetAutomation
{
    [TestFixture("admin", "password")]
    public class Tests
    {
        ChromeDriver driver;
        private string Username;
        private string Password;

        public Tests(string username, string password)
        {
            this.Username = username;
            this.Password = password;
        }

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            MyExtentReport.ExtentReportInit();
        }

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        [Category("smoke")]
        public void NavigatetoEaaAPP()
        {
            MyExtentReport._scenario = MyExtentReport._extentReports.CreateTest("NavigatetoEaaAPP");
            try
            {
                driver.Navigate().GoToUrl("http://eaapp.somee.com/");
                MyExtentReport._scenario.Info("Navigated to EAA App");

                LoginPage loginPage = new LoginPage(driver);
                loginPage.ClickLoginLink();
                MyExtentReport._scenario.Info("Clicked login link");

                loginPage.Login(Username, Password);
                MyExtentReport._scenario.Pass("Login successful");
            }
            catch (Exception ex)
            {
                MyExtentReport._scenario.Fail("Test failed: " + ex.Message);
                throw;
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Dispose();
                driver = null;
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            MyExtentReport.ExtentReportTearDown();
        }

       
    }
}