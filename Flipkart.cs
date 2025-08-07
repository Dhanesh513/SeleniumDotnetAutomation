using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
// Remove or comment out the following line since the 'Utility' namespace does not exist or is not referenced:
// using SeleniumDotnetAutomation.Utility; // Add this if MyExtentReport is in Utility folder

// If MyExtentReport is in a different namespace, use the correct namespace here.
// Otherwise, ensure the file containing MyExtentReport is in the same namespace as this file.

namespace SeleniumDotnetAutomation
{
    public class Flipkart
    {
        [Test]
        public void navigatetoFlipkart()
        {
            IWebDriver driver = new ChromeDriver();
            // Create a test entry in the Extent Report
            MyExtentReport._scenario = MyExtentReport._extentReports.CreateTest("navigatetoFlipkart");
            try
            {
                driver.Navigate().GoToUrl("https://www.flipkart.com/");
                driver.Manage().Window.Maximize();
                MyExtentReport._scenario.Info("Navigated to Flipkart and maximized window.");

                try
                {
                    IWebElement closelogin = driver.FindElement(By.XPath("//span[@role='button']"));
                    closelogin.Click();
                    MyExtentReport._scenario.Info("Closed login popup.");
                    }
                catch (NoSuchElementException)
                {
                    MyExtentReport._scenario.Info("Login popup not found or already closed.");
                    Console.WriteLine("Login popup not found or already closed.");
                }

                string actuvaltitle = driver.Title;
                MyExtentReport._scenario.Info($"Page title: {actuvaltitle}");
                string expectedtitle = "Online Shopping Site for Mobiles, Electronics, Furniture, Grocery, Lifestyle, Books & More. Best Offers!";

                Assert.AreEqual(expectedtitle, actuvaltitle, "Titlemismatching....");
                MyExtentReport._scenario.Pass("Title matched. Test passed.");
            }
            catch (Exception ex)
            {
                MyExtentReport._scenario.Fail("Test failed: " + ex.Message);
                throw;
            }
            finally
            {
                driver.Quit(); // Ensure the driver is closed after the test
            }
        }
    }
}
