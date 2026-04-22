using Apollo.TestProject.Pages;
using Apollo.TestProject.Utilities;
using Apollo247.TestProject.Base_Setup;
using Apollo247.TestProject.Pages;
using Apollo.TestProject.Utilities;
using AventStack.ExtentReports.Gherkin.Model;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AventStack.ExtentReports;

namespace Apollo247.TestProject.Apollo247Tests
{
    [TestFixture("chrome")]// used to specify that the class is a test class 

    internal class TestClass : DriverSetup
    {
        /*Created By: Hitashi Lamba
          Reviewed By:Richa Singh
         */

        public TestClass(string browser) : base(browser) { }

        // Below method is to test the Description page visibility in Medicine Page(Positive Testing)
        [Test]

        public void PageVisibility()
        {
            test = extent.CreateTest("Positive Testing: Description Page Visibility");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage gp = new GetMedicinePage(driver);
            gp.MedicinePageVisibility();
            test.Log(Status.Pass, "Medicine search is functional.");
            test.Log(Status.Info, "Opening the medicine description page.");
            gp.checkPageVisibility();
            test.Log(Status.Pass, "Medicine description page is opened and visible.");


        }
        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */

        // Below method is to test the Search bar functionality (Negative testing)

        [Test]
        public void SearchBar()
        {
            test = extent.CreateTest("Negative Testing: Search for Invalid Medicine");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();;
            test.Log(Status.Info, "Clicking on the search bar.");
            test.Log(Status.Info, "Searching for an invalid medicine.");
            medicinePage.Search();
            test.Log(Status.Pass, "Search for invalid medicine executed.");


        }
        // Below method is to test the Add item functionality in Medicine Page(Functional testing)

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        [Test]
        public void AddFunctionality()
        {
            test = extent.CreateTest("Functional and UI Testing: Add Medicine.");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            test.Log(Status.Info, "Searching Medicine By Category");
            test.Log(Status.Info, "Adding Medicine to the cart and increasing Medicine quantity.");
            medicinePage.AddElement();
            test.Log(Status.Pass, "Medicine added to the cart and quantity increased.");


        }

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        // Below method is to test the filter functionality(Functional testing)

        [Test]
        public void FilterMedicines()
        {
            test = extent.CreateTest("Functional and UI Testing: Filter medicines");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            BrandPage bp = new BrandPage(driver);
            test.Log(Status.Info, "Search Medicine By Brand."); 
            test.Log(Status.Info, "Filtering the medicines via sidebar and dropdown.");
            bp.Filter();
            test.Log(Status.Pass, "Medicines filtered successfully.");


        }

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        // Below method is to test the remove functionality(Functional testing)

        [Test, Category("Test1")]
        public void RemoveItemFromCart()
        {
            test = extent.CreateTest("Functional and UI Testing: Remove medicines from cart");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            test.Log(Status.Info, "Adding Medicine in cart and increasing Medicine quantity.");
            medicinePage.AddElement();
            CartPage cartPage = new CartPage(driver);
            test.Log(Status.Info, "Removing Medicine from cart and reducing the quantity.");
            cartPage.RemoveElement();
            test.Log(Status.Pass, "Medicine quantity reduced and Medicine removed from the cart .");


        }

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        // Below method is to test the Checkout functionality (Functional testing)

        [Test]
        public void CheckOut()
        {
            test = extent.CreateTest("Functional and UI Testing: Checkout");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            LoginPage lp = new LoginPage(driver);
            lp.Login();
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            CartPage cartPage = new CartPage(driver);
            test.Log(Status.Info, "Adding New address.");
            cartPage.CheckOut();
            test.Log(Status.Pass, "Checkout process completeddddd.");


        }

    }
}