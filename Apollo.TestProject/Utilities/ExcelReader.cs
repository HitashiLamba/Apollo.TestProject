using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Apollo.TestProject.Utilities
{
    internal class ExcelReader
    {
       
            string path = @"C:\Users\HLAMBA\source\repos\Apollo.TestProject\Apollo.TestProject\Utilities\ExcelData.xlsx";
        // Method to read data from the Excel file
        public List<string> PagesData()
            {
                List<string> data = new List<string>();
            // Open a file stream for reading with the specified path, file mode, and access level

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook = new XSSFWorkbook(fs); // Create a workbook instance
                    ISheet sheet0 = workbook.GetSheetAt(0);// Get the first sheet (assert file)
                     // Read data from the second sheet and add to the list
                    data.Add(sheet0.GetRow(1).GetCell(1).ToString());// Buy 0
                    data.Add(sheet0.GetRow(2).GetCell(0).ToString());// Add 1
                    data.Add(sheet0.GetRow(3).GetCell(1).ToString());//Direction2
                    data.Add(sheet0.GetRow(4).GetCell(1).ToString());//Trending Searches 3
                    data.Add(sheet0.GetRow(2).GetCell(1).ToString());//sorry 4
                    data.Add(sheet0.GetRow(3).GetCell(0).ToString());//"2" 5
                    data.Add(sheet0.GetRow(1).GetCell(0).ToString());//"1 team in your cart  6

                    ISheet sheet1 = workbook.GetSheetAt(1);// Get the second sheet (send keys file)
                    // Read data from the second sheet and add to the list
                    data.Add(sheet1.GetRow(1).GetCell(4).ToString());// heart 7
                    data.Add(sheet1.GetRow(1).GetCell(2).ToString());//hinjewadi 8
                    data.Add(sheet1.GetRow(1).GetCell(6).ToString());//hitashi 9
                    data.Add(sheet1.GetRow(1).GetCell(1).ToString());//gayatri 10
                    data.Add(sheet1.GetRow(1).GetCell(3).ToString());//tcs 11
                    data.Add(sheet1.GetRow(1).GetCell(7).ToString());//a 12
                    data.Add(sheet1.GetRow(1).GetCell(0).ToString());//phone number 13
                    data.Add(sheet1.GetRow(2).GetCell(4).ToString());// syrup 14
                    data.Add(sheet1.GetRow(1).GetCell(5).ToString());//wqertyuiop 15

                }
            return data;
        }
        // Method to read search data from the Excel file for Data provider
        public List<string> SearchReader(string med1)
        {
            List<string> data1 = new List<string>();
            string[] invalidMed1 = med1.Split(":");// Split the first input string(1:1)
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                IWorkbook workbook = new XSSFWorkbook(fs); // Create a workbook instance
                ISheet sheet1 = workbook.GetSheetAt(1);// Get the second sheet (send keys file)

                // Read specific data from the second sheet and add to the list
                data1.Add(sheet1.GetRow(int.Parse(invalidMed1[0])).GetCell(int.Parse(invalidMed1[1])).ToString());//wqertyuiop 1

            }
            return data1;
        }

    }
}

