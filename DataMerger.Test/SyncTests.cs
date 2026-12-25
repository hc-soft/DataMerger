using DataMerger.Connectors.Options;
using NUnit.Framework;
using System;
using System.IO;
using DataMerger;
using DataMerger.Connectors;
using   DataMerger.Errors;
using System.Linq;
namespace DataMergerTest
{
    public class MergeSyncTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test(Description ="Test merge file on String Key")]
        public void TestMergeSyncStringKey()
        {
            string tempFile = "";
            bool comp = false;
            DataMerger.FileMerger merger = new DataMerger.FileMerger(); 
            try
            {

                
                // Add Connector for File 1
                var connector1 = new CSVFileConnector(new CsvConnectorOptions()
                {
                    Filename= @"Test\TextFile1.txt",
                    KeyColumnsName = new string[] { "id" },
                    Source = "f1."
                });

                merger.AddConnector(connector1);
                // Add Connector for File 2
                var connector2 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename= @"Test\TextFile2.txt",
                    KeyColumnsName = new string[] { "id" },
                    Source = "f2.",
                    Delimiter = ',',
                    Quoted = true,
                    Quote = '\''
                });
                merger.AddConnector(connector2);
                // Add Connector for File 3 (no Header
                var connector3 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename= @"Test\TextFile3.txt",
                    KeyColumnsName = new string[] { "id" },
                    Header = new string[] { "id", "name" },
                    HasHeader = false,
                    Source = "f3."
                });
                merger.AddConnector(connector3);
                // Add Connector for File 4 (fixed)
                var connector4 = new FixedWidthFileConnector( new FixedWidthConnectorOptions()
                {
                    Filename= @"Test\FixedTextFile1.txt",
                    KeyColumnsName = new string[] { "id" },
                    Header = new string[] { "id(0:4)", "name(4:10)" },
                    HasHeader = false,
                    Source = "fixed."
                });
                merger.AddConnector(connector4);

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
                        writer.WriteLine(string.Join(";", merger.GetData().Select(x => x.Value)));
                        // Read Next Line
                        merger.ReadLine();

                    }
                }
                
                comp = System.IO.FileHelper.Compare.CompareFiles(tempFile, @"Results\Merged_Text.txt");
            }
            catch(Exception err)
            {
                Assert.Fail($"Error {err.Message} : {err.StackTrace}");
            }
            finally
            {
                merger.Close();
                File.Move(tempFile, @"Results\Merged_Text_o.txt",true);
                if (File.Exists(tempFile)) File.Delete(tempFile);
                
            }
            Assert.IsTrue(comp, "Generated file is not equal to reference");

            Assert.Pass();
        }

        [Test(Description ="Test merge file on long Key synchrone")]
        public void TestMergeSyncLongKey()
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
                // Add Connector for File 2
                var connector2 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename= @"Test\LongFile2.txt",
                    KeyColumnsName = new string[] { "id:long" },
                    Source = "f2.",
                    Delimiter = ',',
                    Quoted = true,
                    Quote = '"'
                });
                merger.AddConnector(connector2);


                // Add Connector for File 4 (fixed)
                var connector4 = new FixedWidthFileConnector( new FixedWidthConnectorOptions()
                {
                    Filename= @"Test\FixedTextFile1.txt",
                    KeyColumnsName = new string[] { "id" },
                    Header = new string[] { "id:long(0:4)", "name:string(4:10)" },
                    HasHeader = false,
                    Source = "fixed."
                });
                merger.AddConnector(connector4);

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
                comp = System.IO.FileHelper.Compare.CompareFiles(tempFile, @"Results\Merged_Long.txt");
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

        [Test(Description ="Test add same connector twice")]
        public void TestDuplicateConnector()
        {
            FileMerger merger = new FileMerger();
            // Add Connector for File 1
            var connector1 = new CSVFileConnector( new CsvConnectorOptions()
            {
                Filename=@"Test\TextFile1.txt",
                KeyColumnsName = new string[] { "id" },
                Source = "f1."
            });

            merger.AddConnector(connector1);
            merger.Close();
            var ex = Assert.Throws<ArgumentException>(() => { merger.AddConnector(connector1); });
            
            
        }

        [Test(Description ="Test check file not sorted")]
        public void TestLongNotSorted()
        {
            string tempFile = "";
            FileMerger merger = new FileMerger();
            try
            {

                
                // Add Connector for File 1
                var connector1 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename = @"Test\LongFile1ns.txt",
                    KeyColumnsName = new string[] { "id:long" },
                    Source = "f1."
                });

                merger.AddConnector(connector1);
                // Add Connector for File 2
                var connector2 = new CSVFileConnector( new CsvConnectorOptions()
                {
                    Filename = @"Test\LongFile2.txt",
                    KeyColumnsName = new string[] { "id:long" },
                    Source = "f2.",
                    Delimiter = ',',
                    Quoted = true,
                    Quote = '"'
                });
                merger.AddConnector(connector2);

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
            }
            catch(BadSortOrderException errSort)
            {
                Assert.Pass(errSort.Message);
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
            Assert.Fail("Sort error not throws");

        }
      

    }
}