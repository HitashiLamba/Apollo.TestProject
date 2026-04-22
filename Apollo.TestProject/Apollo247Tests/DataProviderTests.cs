using Apollo.TestProject.Pages;
using Apollo.TestProject.Utilities;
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

    internal class DataProviderTests : DriverSetup
    {
        // Constructor to initialize the browser type
        public DataProviderTests(string browser) : base(browser) { }

        /*Created By: Hitashi Lamba
         Reviewed By:Richa Singh
        */
        // Below method is to test the Search page (Negative Testing)
        [Test, TestCaseSource(nameof(DataProvider))]
        public void FunctionalitySearch(string invalid)
        {

            ExcelReader ex = new ExcelReader();
            List<string> data= ex.SearchReader(invalid);

            test = extent.CreateTest("Negative Testing: Search for Invalid Medicine");
            test.Log(Status.Info, "Opening the Get Medicine Page.");
            GetMedicinePage medicinePage = new GetMedicinePage(driver);
            medicinePage.MedicinePageVisibility();
            test.Log(Status.Pass, "Get Medicine Page is visible.");
            test.Log(Status.Info, "Clicking on the search bar.");
            test.Log(Status.Info, "Searching for an invalid medicine.");
            medicinePage.SearchDataProvider(data[0]);
            test.Log(Status.Pass, "Search for invalid medicine executed.");


        }
        // Data provider for the test cases
        static object[] DataProvider =
        {
            new object[]{ "1:5" }, // First invalid data
            new object[]{ "2:5" }//Second invalid data

        };
    }
}
