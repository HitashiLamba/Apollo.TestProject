using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Chrome;
using Apollo247.TestProject.Pages;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;


namespace Apollo247.TestProject.Base_Setup
{
    internal class DriverSetup
    {
        [ThreadStatic] //  declaring thread static IWebDriver instance
        public static IWebDriver driver; // WebDriver instance
        string browser; // Browser type
        public static ExtentReports extent;
        public ExtentTest test;

        // Constructor to initialize the browser type
        public DriverSetup(string browser)
        {
            this.browser = browser;
        }
        [OneTimeSetUp]
        public static void OneTimeSetup() {
            // Initialize ExtentReports instance
            extent = new ExtentReports();
            // Define the file path for the Extent report
            string path = @"C:\Users\HLAMBA\source\repos\Apollo.TestProject\Apollo.TestProject\ExtentReport\Extent1.html";
            // Create an ExtentSparkReporter with the specified path
            var htmlReporter = new ExtentSparkReporter(path);
            extent.AttachReporter(htmlReporter);
        }
        [SetUp]
        public void Setup()
        {
            // Initialize the WebDriver based on the browser type
            if (browser == "chrome")
            {
                driver = new ChromeDriver(); 
            }
            else if (browser == "edge")
            {
                driver = new EdgeDriver(); 
            }
            else if (browser == "firefox")
            {
                driver = new FirefoxDriver(); 
            }

            driver.Navigate().GoToUrl("https://www.apollo247.com/"); // Navigate to the specified URL
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(20); // Set implicit wait timeout
            driver.Manage().Window.Maximize(); // Maximize the browser window
        }
        [OneTimeTearDown]
        public static void OneTimeTearDown() {
            // Flush the ExtentReports instance to ensure all data is written to the report
            extent.Flush();
        
        }
        [TearDown]
        public void Teardown()
        {
            Screenshot screen = ((ITakesScreenshot)driver).GetScreenshot();
            string path = Path.Combine(@"C:\Users\HLAMBA\source\repos\Apollo.TestProject\Apollo.TestProject\Screenshot\" + TestContext.CurrentContext.Test.MethodName + ".png");
            // Ensure the directory exists, creating it if necessary
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Open a file stream to create the screenshot file and write the screenshot data to it
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                fs.Write(screen.AsByteArray, 0, screen.AsByteArray.Length);
                fs.Flush();
            }
            // Add the screenshot to the test report
            test.AddScreenCaptureFromPath(path);

            // Get the current test status
            var status =TestContext.CurrentContext.Result.Outcome.Status;
            // Log the test result based on the test status
            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                test.Log(Status.Fail, "Test Failed");

            }   
            else
            {
                test.Log(Status.Pass, "Test Passed");

            }
            // Close the browser
            driver.Close();
            //driver.Dispose();
        }
    }
}