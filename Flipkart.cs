using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SeleniumDotnetAutomation
{
    public class Flipkart
    {
        [Test]
        public void navigatetoFlipkart()
        {
            IWebDriver driver = new ChromeDriver();
            try
            {
                driver.Navigate().GoToUrl("https://www.flipkart.com/");
                driver.Manage().Window.Maximize();
                try
                {
                    IWebElement closelogin = driver.FindElement(By.XPath("//span[@role='button']"));
                    closelogin.Click();
                }
                catch (NoSuchElementException)
                {
                    
                    Console.WriteLine("Login popup not found or already closed.");

                }
               string actuvaltitle= driver.Title;
                Console.WriteLine(actuvaltitle);
                String expectedtitle = "Online Shopping Site for Mobiles, Electronics, Furniture, Grocery, Lifestyle, Books & More. Best Offers!";
                Assert.AreEqual(expectedtitle, actuvaltitle, "Titlemismatching....");
            }
            finally
            {
                               driver.Quit(); // Ensure the driver is closed after the test
            }


        }


    }
}
