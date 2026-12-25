using DataMerger.Connectors.ExcelXML;
using NUnit.Framework;
using System;
using System.IO;
using DataMerger;
using DataMerger.Connectors;
using DataMerger.Connectors.Options;
using DataMerger.Errors;
using System.Linq;
namespace DataMergerTest
{
    public class ExcelTests
    {
        [SetUp]
        public void Setup()
        {
        }

      

        [Test(Description = "Test Excel Workbook")]
        public static void TestExcelWorkbook()
        {
            ExcelWorkbook wb = new ExcelWorkbook();
            wb.Open(@"Test\test.xlsx");
            var s = wb.Sheets[0];

            var n = $"{s.Name}";
            foreach (var ro in s)
            {
                Console.WriteLine(string.Join(",", ro));
            }


            s = wb.Sheets[1];
            var r = s.Rows[0][1];
            var s3 = wb.GetSheet("sheet3");
            foreach (var ro in s)
            {
                Console.WriteLine(string.Join(",", ro));
            }
            wb.Close();
            Assert.Pass();
        }

        [Test(Description = "Test Excel Connector")]
        public static void TestExcelConnector()
        {
            Console.WriteLine("Test Excel Connector");
            var connectorExcel = new ExcelFileConnector(new ExcelConnectorOptions()
            {
                Filename= @"Test\test.xlsx",
                KeyColumnsName = new string[] { "Id:long" },
                Source = "e1.",
                SheetName = "$1"
            });

            connectorExcel.Open();
            if (!Directory.Exists("Output")) Directory.CreateDirectory("Output");

            using (var writer = File.CreateText(@"Output\ExcelConnectorTest.csv"))
            {
                writer.WriteLine(string.Join(",", connectorExcel.Options.HeaderInformation.Select(x => $"\"{x.DisplayColumnName}\"")));
                while (connectorExcel.ReadLine())
                {
                    writer.WriteLine(string.Join(",", connectorExcel.GetData().Select(x => $"\"{x}\"")));

                }
            }
            connectorExcel.Close();
            File.Delete(@"Output\ExcelConnectorTest.csv");
            Assert.Pass();
        }
        [Test(Description = "Test merge file on long Key synchrone with Excel and CSV")]
        public void TestMergeSyncLongKeyExcel()
        {
            bool comp = false;
            string tempFile = "";
            FileMerger merger = new FileMerger();
            try
            {
                // Add Connector for File 1
                var connector1 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename= @"Test\LongFile1.txt",
                    KeyColumnsName = new string[] { "id:long" },
                    Source = "f1."
                });

                merger.AddConnector(connector1);

                var connectorExcel = new ExcelFileConnector(new ExcelConnectorOptions()
                {
                    Filename= @"Test\test.xlsx",
                    KeyColumnsName = new string[] { "Id:long" },
                    Source = "e1.",
                    SheetName = "$1"
                });
                merger.AddConnector(connectorExcel);


                // Open files
                merger.Open();
                tempFile = Path.GetTempFileName();
                using (var writer = File.CreateText(tempFile))
                {
                    // Write header
                    writer.WriteLine(string.Join(";", merger.Columns));
                    // Read lines
                    while (!merger.EndOfData)
                    {

                        // Fill Data
                        merger.FillData();
                        // Write merged data
                        writer.WriteLine(string.Join(";", merger.GetData().Select(x => x.GetFormattedString())));
                        // Read Next Line
                        merger.ReadLine();

                    }
                }
                comp = System.IO.FileHelper.Compare.CompareFiles(tempFile, @"Results\Merged_ExcelLong.txt");
            }
            catch (Exception err)
            {
                Assert.Fail($"Error {err.Message} : {err.StackTrace}");
            }
            finally
            {
                merger.Close();
                if (File.Exists(tempFile)) File.Delete(tempFile);

            }
            Assert.IsTrue(comp, "Generated file is not equal to reference");

            Assert.Pass();
        }
    }
}