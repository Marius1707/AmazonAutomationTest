using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AmazonAutomatinTest
{
    abstract class Program
    {
        static void Main()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            try
            {
                driver.Navigate().GoToUrl("https://www.amazon.com");
                Thread.Sleep(2000);

                IWebElement searchBox = driver.FindElement(By.Id("twotabsearchtextbox"));
                searchBox.SendKeys("computer");
                searchBox.Submit();
                Thread.Sleep(2000);

                IWebElement header = driver.FindElement(By.Id("nav-logo-sprites"));

                if (header.Displayed)
                    Console.WriteLine("Test Passed: Amazon header is displayed correctly.");
                else
                    Console.WriteLine("Test Failed: Amazon header is not displayed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during execution: " + ex.Message);
            }
            finally
            {
                Thread.Sleep(2000);
                driver.Quit();
            }
        }
    }
}