using Apollo.TestProject.Utilities;
using NUnit.Framework.Legacy;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using SeleniumExtras.WaitHelpers;
using WindowsInput;
using AventStack.ExtentReports.Gherkin.Model;

internal class GetMedicinePage
{
    IWebDriver driver;
    WebDriverWait wait;
    List<string> data; // List to hold data from ExcelReader

    public GetMedicinePage(IWebDriver driver)
    {
        this.driver = driver;
        PageFactory.InitElements(driver, this); // Initialize PageFactory elements
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        ExcelReader ex = new ExcelReader();//calling PagesData methodd of ExcelReader class
        data = ex.PagesData();
    }
    // Method to handle popups using InputSimulator
    public void popup_handle()
    {
        var simultor = new InputSimulator();
        simultor.Mouse.MoveMouseTo(17000, 19000);// Move mouse to specific coordinates
        simultor.Mouse.LeftButtonDown(); //Simulate left mouse button down
        simultor.Mouse.LeftButtonUp();// Simulate left mouse button up
    }
    // WebElement for the "Buy Medicines & Essentials" button
    [FindsBy(How = How.XPath, Using = "//h2[text()='Buy Medicines & Essentials']/parent::a/parent::div")] private IWebElement getMedicinesButton;

    // Method to navigate to medicine page
    public void MedicinePageVisibility()
    {
        IJavaScriptExecutor js = (IJavaScriptExecutor)driver; // Create an instance of JavaScriptExecutor
        js.ExecuteScript("arguments[0].click();", getMedicinesButton);// Click the button using JavaScript
        Thread.Sleep(4000);// Wait for 4 seconds
        popup_handle();
        Thread.Sleep(2000);
    }
    // WebElements for various elements on the page

    [FindsBy(How = How.CssSelector, Using = "h1.buyMedicineTitle")] private IWebElement pageName;
    [FindsBy(How = How.ClassName, Using = "Home_searchSelectMain__VL1lN")] private IWebElement SearchPage;
    [FindsBy(How = How.Id, Using = "searchProduct")] private IWebElement SearchBar;
    [FindsBy(How = How.XPath, Using = "//li[@class='ProductSuggestion_suggestionList__mijPN'][1]/descendant::h2[1]")] private IWebElement listElement;
    [FindsBy(How = How.XPath, Using = "//span[text()='Add to Cart']")] private IWebElement addToCartButton;
    [FindsBy(How = How.XPath, Using = "//span[text()='Directions for use']")] private IWebElement directionForUse;
    [FindsBy(How = How.XPath, Using = "//div[@class='PdpImagePlaceholder_title__kN_jC']/descendant::h1")] private IWebElement medicineName;

    // Method to check the visibility of the page and perform actions
    public void checkPageVisibility()
    {
        string pageTiTle = pageName.Text; // Get the page title
        Assert.That(pageTiTle == data[0]); // Assert that the page title matches the expected value

        wait.Until(ExpectedConditions.ElementToBeClickable(SearchPage)); // Wait until the search page is clickable
        SearchPage.Click();// Click the search page
        wait.Until(ExpectedConditions.ElementToBeClickable(SearchBar));
        SearchBar.Click();
        SearchBar.SendKeys(data[7]);

        wait.Until(ExpectedConditions.ElementToBeClickable(listElement));
        listElement.Click();

        wait.Until(ExpectedConditions.ElementToBeClickable(medicineName));
        string medicineTitle = medicineName.Text; // Get the medicine title
        if (medicineTitle.Contains(data[7])) // Check if the medicine title contains the search term
        {
            Assert.Pass($"The medicine name contains {data[7]}.");// Pass the test if it does
        }
        else
        {
            Assert.Fail($"The medicine name does not contain {data[7]}.");// Fail the test if it doesn't
        }

        wait.Until(ExpectedConditions.ElementToBeClickable(addToCartButton));
        string cart = addToCartButton.Text;
        Console.WriteLine(cart);
        ClassicAssert.AreEqual(cart, data[1]);

        wait.Until(ExpectedConditions.ElementToBeClickable(directionForUse));
        string useDirection = directionForUse.Text;
        Assert.That(useDirection == data[2]);
    }

    // WebElements for search page elements
    [FindsBy(How = How.ClassName, Using = "RecentSearchTermsList_title__U_czU")] private IWebElement SeachPageTitle;
    [FindsBy(How = How.XPath, Using = "//div[@class='RecentSearch_notFoundScreen__6993u']/descendant::p")] private IWebElement FindMedicine;

    // Method to perform a search and validate results
    public void Search()
    {
        wait.Until(ExpectedConditions.ElementToBeClickable(SearchPage));
        SearchPage.Click();
        string heading = SeachPageTitle.Text;
        Console.WriteLine(data[3]);
        Assert.That(heading == data[3]);
        wait.Until(ExpectedConditions.ElementToBeClickable(SearchBar));
        SearchBar.Click();
        SearchBar.SendKeys(data[15]);

        wait.Until(ExpectedConditions.ElementToBeClickable(FindMedicine));
        string InvalidMedicine = FindMedicine.Text;
        Console.WriteLine(InvalidMedicine);
        Assert.That(InvalidMedicine == data[4]); //Check if actual result matches the expected result
    }
    // Method to perform a search with a data provider
    public void SearchDataProvider(string invalid)
    {
        wait.Until(ExpectedConditions.ElementToBeClickable(SearchPage));
        SearchPage.Click();
        string heading = SeachPageTitle.Text;
        Assert.That(heading == data[3]);
        wait.Until(ExpectedConditions.ElementToBeClickable(SearchBar));
        SearchBar.Click();
        SearchBar.SendKeys(invalid);//sending data using data provider

        wait.Until(ExpectedConditions.ElementToBeClickable(FindMedicine));
        string InvalidMedicine = FindMedicine.Text;
        Console.WriteLine(InvalidMedicine);
        Assert.That(InvalidMedicine == data[4]);
    }
    // WebElements for adding elements to the cart
    [FindsBy(How = How.XPath, Using = "//div[@id='SKU Widget 4 Web']")] private IWebElement sectionTitle;
    [FindsBy(How = How.XPath, Using = "//p[text()='Value Deals at Rs 100']")] private IWebElement scrollButton;
    [FindsBy(How = How.XPath, Using = "//div[@id='SKU Widget 4 Web']/descendant::button[3]")] private IWebElement addElement1;
    [FindsBy(How = How.XPath, Using = "//div[@id='SKU Widget 4 Web']/descendant::button[4]")] private IWebElement addElement2;
    [FindsBy(How = How.XPath, Using = "//div[@class='p__']/descendant::p[2]")] private IWebElement cartItemCount;
    [FindsBy(How = How.XPath, Using = "//span[text()='View Cart']")] private IWebElement viewCart;
    [FindsBy(How = How.XPath, Using = "(//span[@aria-label='Increase button'])[1]")] private IWebElement increaseCount;

    // Method to add elements to the cart and validate the count
    public void AddElement()
    {
        Actions act = new Actions(driver);// Create an instance of Actions for advanced user interactions
        act.MoveToElement(sectionTitle).Build().Perform();// Move to the section title 
        act.MoveToElement(scrollButton).Build().Perform();
        wait.Until(ExpectedConditions.ElementToBeClickable(addElement1));
        addElement1.Click();
        wait.Until(ExpectedConditions.ElementToBeClickable(increaseCount));
        increaseCount.Click();
        wait.Until(ExpectedConditions.ElementToBeClickable(addElement2));
        addElement2.Click();
        wait.Until(ExpectedConditions.ElementToBeClickable(addElement2));

        string[] itemCount = cartItemCount.Text.Split(" ");
        Console.WriteLine(itemCount[0]);
        Assert.That(itemCount[0] == data[5]);
        wait.Until(ExpectedConditions.ElementToBeClickable(viewCart));
        viewCart.Click();
        
    }
}