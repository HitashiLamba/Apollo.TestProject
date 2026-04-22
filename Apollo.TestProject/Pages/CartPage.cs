using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;
using Apollo.TestProject.Utilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Apollo.TestProject.Pages
{
    internal class CartPage
    {
        IWebDriver driver; // WebDriver instance
        WebDriverWait wait; // WebDriverWait instance for explicit waits
        Actions act; // Actions instance for advanced user interactions
        List<string> data; // List to hold data from Excel
        string place; // Placeholder for place data
        string name; // Placeholder for name data
        string location; // Placeholder for location data
        string landmark1; // Placeholder for landmark data

        // Constructor to initialize WebDriver and other components
        public CartPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));// Initialize WebDriverWait with a timeout of 10 seconds to use explicit wait
            act = new Actions(driver);// Create an instance of the Actions class to perform complex user interactions
            ExcelReader ex = new ExcelReader();
            data = ex.PagesData();//Calling ExcelReader class method 
            //data=ExcelReader.PageVisibility();


        }
        // WebElements for various elements on the page

        [FindsBy(How = How.XPath, Using = "(//button[@class='MedicineProductCard_cartItemsListRemove__h_AZB']/descendant::i)[2]")] private IWebElement removeElement;
        [FindsBy(How = How.XPath, Using = "(//button[@class='MedicineProductCard_btn__cN5Ek MedicineProductCard_itemDecrese__nkSMo'])[1]")] private IWebElement decreseItemCount;
        [FindsBy(How = How.XPath, Using = "//div[@class='CartLanding_sectionHeader__24EK1 CartLanding_padTopItems__IZjNM']/child::span")] private IWebElement cartTitle;

        // Method to remove and reduce the quantity of an element from the cart
        public void RemoveElement() {

            wait.Until(ExpectedConditions.ElementToBeClickable(removeElement));//using Explicit wait
            removeElement.Click();//clicking on the element
            wait.Until(ExpectedConditions.ElementToBeClickable(decreseItemCount));
            decreseItemCount.Click();
            string title =cartTitle.Text;//getting the text of the element
            Console.WriteLine(title);
            Assert.That(title== data[6]);//Comparing the actual text with expected text.

        }
        // Method to remove previous data from input field
        public void ChangeData(IWebElement element1,string value)
        {
            element1.Click();
            //using action class to use keyboard keys
            act.KeyDown(Keys.Control).SendKeys(data[12]).KeyUp(Keys.Control).SendKeys(Keys.Backspace).Build().Perform();
            element1.SendKeys(value);//used send keys to send the data
        }

        // WebElements for address-related elements on the page
        [FindsBy(How = How.XPath, Using = "//span[text()='SEARCH LOCATION']/parent::button")] private IWebElement searchLocation;
        [FindsBy(How = How.XPath, Using = "//input[@type='text']")] private IWebElement search;
        [FindsBy(How = How.XPath, Using = "//span[text()='CONFIRM LOCATION']/parent::button")] private IWebElement confirmLocation;
        [FindsBy(How = How.XPath, Using = "//label[text()='Bill to*']/following-sibling::div/child::input")] private IWebElement billerName;
        [FindsBy(How = How.CssSelector, Using = "input[placeholder = '*House no | Apartment name']")] private IWebElement houseNumber;
        [FindsBy(How = How.XPath, Using = "//button[text()='Office']")] private IWebElement addressNickName;
        [FindsBy(How = How.CssSelector, Using = "input[placeholder='Landmark (Optional)']")] private IWebElement landmark;
        [FindsBy(How = How.XPath, Using = "//span[text()='SAVE ADDRESS']")] private IWebElement saveAddress;
        [FindsBy(How = How.XPath, Using = "//div[@class='EP PatientCartItems_fullBtn__J8UMu']/child::button")] private IList<IWebElement> gotItButton;
        [FindsBy(How = How.ClassName, Using = "CartAddress_addActions__V6XKJ")] private IWebElement changeAddress;
        [FindsBy(How = How.XPath, Using = "//li[@class='ViewAllAddress_addressList__ud0Xc'][1]")] private IWebElement selectaddress;
        [FindsBy(How = How.XPath, Using = "//span[@aria-label='close button']")] private IWebElement closeButton;
        [FindsBy(How = How.CssSelector, Using = "button[title = 'Proceed to pay bill']")] private IWebElement proceed;
        [FindsBy(How = How.XPath, Using = "//div[@class='CircleDetails_leftBx__1qPV_ CircleDetails_skipButtonBx__9j6CW']")] private IList<IWebElement> skipButton;
        [FindsBy(How = How.ClassName, Using = "ViewAllAddress_addAddressBtn__KxevG")] private IWebElement addAdress;

        // Method to enter address data
        public void AddressData()
        {
            searchLocation.Click();
            search.Click();
            search.SendKeys(data[8]);//sending data from excel file
            Thread.Sleep(10000);
            act.MoveToLocation(520, 300).Click().Build().Perform();//used to move to a element using x and y axis.
            Thread.Sleep(10000);
            wait.Until(ExpectedConditions.ElementToBeClickable(confirmLocation));
            confirmLocation.Click();
            ChangeData(billerName, data[9]);//calling ChangeData method
            ChangeData(houseNumber, data[10]);
            act.MoveToElement(addressNickName).Build().Perform();
            ChangeData(landmark, data[11]);
            Thread.Sleep(2000);
           
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].click();", addressNickName);
            Thread.Sleep(2000);
            wait.Until(ExpectedConditions.ElementToBeClickable(saveAddress));
            js.ExecuteScript("arguments[0].click();", saveAddress);
            if (gotItButton.Count > 0 && gotItButton[0].Displayed)//checking if element exits
            {
                IWebElement okButton = gotItButton[0];
                okButton.Click();

            }
            Thread.Sleep(2000);
            wait.Until(ExpectedConditions.ElementToBeClickable(changeAddress));
            changeAddress.Click();
            selectaddress.Click();
            Thread.Sleep(2000);
            //closeButton.Click();
            //Thread.Sleep(2000);
            proceed.Click();
            Thread.Sleep(2000);
            if (skipButton.Count > 0 && skipButton[0].Displayed)
            {
                IWebElement skip = skipButton[0];
                skip.Click();

            }
            Thread.Sleep(2000);

        }
        // WebElements for checkout-related elements on the page
        [FindsBy(How = How.XPath, Using = "//span[text()='View Cart']")] private IList<IWebElement> viewCart;
        [FindsBy(How = How.XPath, Using = "//div[@id='SKU Widget 4 Web']")] private IWebElement sectionTitle;
        [FindsBy(How = How.XPath, Using = "//p[text()='Value Deals at Rs 100']")] private IWebElement scrollButton;
        [FindsBy(How = How.XPath, Using = "//div[@id='SKU Widget 4 Web']/descendant::button[3]")] private IWebElement addElement1;
        [FindsBy(How = How.CssSelector, Using = "div.CartAddress_addressAction__yjo_a")] private IList<IWebElement> addAddress;

        public void CheckOut()
        {

            if (viewCart.Count > 0 && viewCart[0].Displayed)
            {
                // Check if the cart element  is present
                IWebElement viewCartElement = viewCart[0];
                wait.Until(ExpectedConditions.ElementToBeClickable(viewCartElement));
                viewCartElement.Click();
                Thread.Sleep(2000);
            }
            else
            {
                Actions act = new Actions(driver);//used action class to replicate mouse functionality
                act.MoveToElement(sectionTitle).Build().Perform();//used to scroll
                Thread.Sleep(2000);
                act.MoveToElement(scrollButton).Build().Perform();
                addElement1.Click();

                // Then click on "View Cart"
                IWebElement viewCartElement = viewCart[0];
                wait.Until(ExpectedConditions.ElementToBeClickable(viewCartElement));
                viewCartElement.Click();

            }
            if (addAddress.Count > 0 && addAddress[0].Displayed)
            {
                // Check if the "add address" element is present
                IWebElement addCartAddress = addAddress[0];
                wait.Until(ExpectedConditions.ElementToBeClickable(addCartAddress));
                addCartAddress.Click();
                AddressData(); // Call the AddressData method to enter address details

            }
            else
            {
                Thread.Sleep(2000);
                wait.Until(ExpectedConditions.ElementToBeClickable(changeAddress));
                changeAddress.Click();
                addAdress.Click();
                AddressData();// Call the AddressData method to enter address details

            }

        }
    }
}
