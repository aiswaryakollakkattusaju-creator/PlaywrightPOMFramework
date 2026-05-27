using NUnit.Framework;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PageObjectModelPW.utilities
{
    class DataUtil
    {
        public static IEnumerable<TestCaseData> GetTestDataFromExcel(string filePath, string sheetName, List<string> columnNames)
        {
            var testData = new List<TestCaseData>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Excel file data source missing at path: {filePath}");
            }

            // Explicitly set the EPPlus LicenseContext to prevent initialization exceptions
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Load Excel file
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                // Case-insensitive lookups for sheets
                var worksheet = package.Workbook.Worksheets
                    .FirstOrDefault(s => s.Name.Equals(sheetName, StringComparison.OrdinalIgnoreCase));

                if (worksheet == null)
                {
                    var availableSheets = string.Join(", ", package.Workbook.Worksheets.Select(s => $"'{s.Name}'"));
                    throw new ArgumentException($"Sheet '{sheetName}' not found in the Excel file. Available sheets: {availableSheets}");
                }

                // Find column indices for specified column names
                var columnIndices = new Dictionary<string, int>();
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    var cellValue = worksheet.Cells[1, col].Value?.ToString()?.Trim();
                    if (cellValue != null && columnNames.Contains(cellValue))
                    {
                        columnIndices[cellValue] = col;
                    }
                }

                // Check if all column names are found
                foreach (var columnName in columnNames)
                {
                    if (!columnIndices.ContainsKey(columnName))
                    {
                        throw new ArgumentException($"Column name '{columnName}' not found in worksheet '{sheetName}'.");
                    }
                }

                // Read test data
                for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                {
                    var data = new List<string>();
                    foreach (var columnName in columnNames)
                    {
                        data.Add(worksheet.Cells[row, columnIndices[columnName]].Value?.ToString());
                    }
                    testData.Add(new TestCaseData(data.ToArray()));
                }
            }

            return testData;
        }
    }
}