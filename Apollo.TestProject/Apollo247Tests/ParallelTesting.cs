using Apollo.TestProject.Pages;
using Apollo247.TestProject.Base_Setup;
using Apollo247.TestProject.Pages;
using AventStack.ExtentReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apollo.TestProject.Apollo247Tests
{
    [TestFixture("chrome")]// used to specify that the class is a test class 

    [Parallelizable(ParallelScope.All)]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    internal class ParallelTesting : DriverSetup
    {
        /*Created By: Hitashi Lamba
          Reviewed By:Richa Singh
         */
        public ParallelTesting(string browser) : base(browser) { }


        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        [Test]
        // Below method is to test the Description page visibility in Medicine Page(Positive Testing)

        public void PageVisibility()
        {

            test = extent.CreateTest("Positive Testing: Description Page Visibility");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage gp = new GetMedicinePage(driver);
            gp.MedicinePageVisibility();
            test.Log(Status.Pass, "Get Medicine Page is visible.");
            test.Log(Status.Info, "Clicking on search  bar");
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
            medicinePage.MedicinePageVisibility();
            test.Log(Status.Pass, "Get Medicine Page is visible.");
            test.Log(Status.Info, "Clicking on the search bar.");
            test.Log(Status.Info, "Searching for an invalid medicine.");
            medicinePage.Search();
            test.Log(Status.Pass, "Search for invalid medicine executed.");
        }

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        // Below method is to test the Add item functionality in Medicine Page(Functional testing)

        [Test]
        public void AddFunctionality()
        {
            test = extent.CreateTest("Functional and UI Testing: Add Medicine.");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            test.Log(Status.Pass, "Get Medicine Page is visible.");
            test.Log(Status.Info, "Search Medicine By Category");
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

        [Test]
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
        [Ignore("This test case is ignored due to OTP issue")]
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
            test.Log(Status.Pass, "Checkout process completed.");


        }
    }
}

