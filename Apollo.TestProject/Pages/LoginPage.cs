using Apollo.TestProject.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.PageObjects;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsInput;

namespace Apollo247.TestProject.Pages
{
    internal class LoginPage
    {
        IWebDriver driver;
        WebDriverWait wait;
        List<string> data;
       
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            PageFactory.InitElements(driver, this);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);//used wait
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            ExcelReader ex = new ExcelReader();
            data = ex.PagesData();//calling ExcelReader method

        }
        // WebElements for various elements on the Login page
        [FindsBy(How = How.Id, Using = "loginPopup")] private IWebElement loginButton;
        [FindsBy(How = How.Name, Using = "mobileNumber")] private IWebElement mobileNumber;
        [FindsBy(How = How.ClassName, Using = "SignIn_submitBtn__k9oGb")] private IWebElement continueButton;
        [FindsBy(How = How.XPath, Using = "//button[text()='Verify']")] private IWebElement verifyButton;
        [FindsBy(How = How.XPath, Using = "//h2[text()='Buy Medicines & Essentials']/parent::a/parent::div")] private IWebElement getMedicinesButton;

        // Method to perform login
        public void Login()
        {
            loginButton.Click();
            IWebElement mobileNumberField = mobileNumber;// Get the mobile number field
            mobileNumberField.SendKeys(data[13]);// Enter the mobile number from Excel data
            continueButton.Click();
            wait.Until(ExpectedConditions.ElementToBeClickable(verifyButton));// Wait until the verify button is clickable
            verifyButton.Click();// Click the verify button
        
         }
    }
}