//using OfficeOpenXml;
//using System;
//using System.Collections.Generic;
//using System.IO;

//public class ExcelHelper
//{
//    public static List<Dictionary<string, string>> ReadExcelFile(string filePath)
//    {
//        var result = new List<Dictionary<string, string>>();

//        // Open the Excel file
//        using (var package = new ExcelPackage(new FileInfo(filePath)))
//        {
//            var worksheet = package.Workbook.Worksheets[0]; // Get the first worksheet
//            var rowCount = worksheet.Dimension.Rows;
//            var colCount = worksheet.Dimension.Columns;

//            // Get the header row
//            var headers = new List<string>();
//            for (int col = 1; col <= colCount; col++)
//            {
//                headers.Add(worksheet.Cells[1, col].Text);
//            }

//            // Read the data
//            for (int row = 2; row <= rowCount; row++)
//            {
//                var rowDict = new Dictionary<string, string>();
//                for (int col = 1; col <= colCount; col++)
//                {
//                    var header = headers[col - 1];
//                    var value = worksheet.Cells[row, col].Text;
//                    rowDict[header] = value;
//                }
//                result.Add(rowDict);
//            }
//        }

//        return result;
//    }
//}

using System;
using System.Collections.Generic;
using System.IO;
using OfficeOpenXml;

public class EmployeeData
{
    public string EmpNo { get; set; }
    public string EmpName { get; set; }
    public string EmpBday { get; set; }
    public string EmpGender { get; set; }
    public string EmpContact { get; set; }
}

public static class ExcelHelper
{
    public static List<EmployeeData> ReadExcelFile(string filePath)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        var employees = new List<EmployeeData>();

        using (var package = new ExcelPackage(new FileInfo(filePath)))
        {
            // Try to get worksheet by name, fallback to first sheet
            var worksheet = package.Workbook.Worksheets["Employees"]
                            ?? package.Workbook.Worksheets[0];

            if (worksheet == null || worksheet.Dimension == null)
                return employees; // no data

            int rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++) // skip header
            {
                employees.Add(new EmployeeData
                {
                    EmpNo = worksheet.Cells[row, 1].Text,
                    EmpName = worksheet.Cells[row, 2].Text,
                    EmpBday = worksheet.Cells[row, 3].Text,
                    EmpGender = worksheet.Cells[row, 4].Text,
                    EmpContact = worksheet.Cells[row, 5].Text
                });
            }
        }
        return employees;
    }
}
