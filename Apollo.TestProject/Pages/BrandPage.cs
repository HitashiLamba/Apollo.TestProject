using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Emit;
using OpenQA.Selenium.Interactions;
using NPOI.OpenXmlFormats.Spreadsheet;
using static Microsoft.IO.RecyclableMemoryStreamManager;
using SeleniumExtras.WaitHelpers;
using static NPOI.HSSF.Util.HSSFColor;
using OpenQA.Selenium.DevTools.V118.Autofill;

namespace Apollo.TestProject.Pages
{
    internal class BrandPage
    {
        IWebDriver driver;
        WebDriverWait wait;
        // Constructor to initialize WebDriver and other components
        public BrandPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);//used to initialize all WebElements
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));//using Implicit wait

        }
        // WebElements for various elements on the page
        [FindsBy(How = How.XPath, Using = "//div[@id='Shop By Brand Web']")] private IWebElement sectionTitle;
        [FindsBy(How = How.XPath, Using = "//a[@href='/shop-by-brand/aveeno']/parent::div")] private IWebElement searchByBrand;
        [FindsBy(How = How.Id, Using = "checkboxcategory2")] private IWebElement filterField;
        [FindsBy(How = How.XPath, Using = "//label[text()='dry skin']/preceding-sibling::input")] private IWebElement filterElement1;
        [FindsBy(How = How.ClassName, Using = "ProductSortWeb_ddMain__34yMl")] private IWebElement dropDown;
        [FindsBy(How = How.XPath, Using = "//div[@class='ProductSortWeb_ddSection__v26yC']/child::div[2]")] private IWebElement dropDownElement;
        [FindsBy(How = How.XPath, Using = "//label[@for='checkboxcategory3']")] private IWebElement filterField2;
        [FindsBy(How = How.XPath, Using = "//label[text()='paraben free']/preceding-sibling::input")] private IWebElement filterElement2;
        [FindsBy(How = How.XPath, Using = "//div[text()='Regime']")] private IWebElement regime;

        // Method to apply filters on the brand page
        public void Filter() {
            Actions act = new Actions(driver);
          
            act.MoveToElement(sectionTitle).Build().Perform();
            wait.Until(ExpectedConditions.ElementToBeClickable(searchByBrand));
            //try and catch block to handle Exception
            try
            {
                searchByBrand.Click();
            }
            catch (ElementNotInteractableException)
            {
                //Button is not interactable, therefore used JavaScript to click it
                IJavaScriptExecutor js1= (IJavaScriptExecutor)driver;
                js1.ExecuteScript("arguments[0].click();", searchByBrand);
            }
            //Explicit conversion of driver into IJavaScriptExecutor
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            //Clicking on an Element using Javascript
            js.ExecuteScript("arguments[0].click();", filterField);
            js.ExecuteScript("arguments[0].click();", filterElement1);
            js.ExecuteScript("arguments[0].click();", filterField2);
            //Using MoveToElement to scroll to the element
            act.MoveToElement(filterElement2).Build().Perform();
            js.ExecuteScript("arguments[0].click();", filterElement2);

            // Click the dropdown element and select element from it.
            dropDown.Click();
            dropDownElement.Click();
          
        }
    }
}
