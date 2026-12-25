using DataMerger.Connectors.ExcelXML;
using DataMerger.Connectors.Options;
using System;
using System.Collections.Generic;
using System.IO;
using DataMerger;
using DataMerger.Connectors;
using System.Linq;

namespace DataMergerNetCoreDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            //CreateTestCSVFile("csv", 1600123);
            //TestSortCSV();
            TestExcelConnector();
            //TestText();
            TestLong();
        }

        public static void CreateTestCSVFile(string delimiter, int length)
        {
            string[] row = new string[3];
            List<int> ids = new List<int>();
            var rand = new Random();
            for(int i=1;i<=length;i++)
            {
                ids.Add(i);
            }
            
            using (var writer = File.CreateText(@"Test\LongFileToSort.csv"))
            {
                row[0]="Id";
                row[1] = "Label";
                row[2] = "Comment";
                if (delimiter == "csv")
                    writer.WriteLine(string.Join(",", row.Select(x => $"\"{x}\"")));
                else
                    writer.WriteLine(string.Join(delimiter, row));
                int index = 0;
                for(int i=0;i<length;i++ )
                {
                    
                    if (ids.Count > 1)
                    {
                        index = rand.Next(ids.Count - 1);

                    }
                    else
                    {
                        index = 0;
                    }
                    row[0] = ids[index].ToString();
                    ids.RemoveAt(index);
                    row[1] = "Name " + row[0];
                    row[2] = "Comment " + row[0];
                    if (delimiter == "csv")
                        writer.WriteLine(string.Join(",", row.Select(x => $"\"{x}\"")));
                    else
                        writer.WriteLine(string.Join(delimiter, row));
                }
            }
        }
        public static void TestSortCSV()
        {
            int buffer = 1000000;
            Console.WriteLine("Test Sort CSV Connector");
            var watch = new System.Diagnostics.Stopwatch();
            watch.Start();
            var connector = new CSVFileConnector( new CsvConnectorOptions()
            {
                Filename= @"Test\LongFileToSort.csv",
                KeyColumnsName = new string[] { "Id:long" },
                Source = "",
                Delimiter = ',', Quote='"',Quoted=true
            });

            //connector.Open();
            //connector.SetKeyValues(null);
            if (!Directory.Exists("Output")) Directory.CreateDirectory("Output");
            connector.Sort();
            int nb = 0;
            //int nb =SortFile.Sort(connector,  @"Output\LongFile1Sorted.csv", @"C:\Temp\sort_chunk-{num}-{step}.tmp",buffer:buffer);
            using(var writer = File.CreateText(@"Output\LongFile1Sorted.csv"))
            {
                connector.Open();
                
                writer.WriteLine(string.Join(",", connector.Options.HeaderInformation.Select(x => $"\"{x.DisplayColumnName}\"")));
                while (connector.ReadLine())
                {
                    nb++;
                    writer.WriteLine(string.Join(",", connector.GetData().Select(x => $"\"{x}\"")));

                }
            }
            watch.Stop();
            Console.WriteLine($"{nb} Row sorted in {watch.Elapsed} with Buffer {buffer} rows per chunk");
            connector.Close();
        }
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
        }

        public static void TestExcelConnector()
        {
            Console.WriteLine("Test Excel Connector");
            var connectorExcel = new ExcelFileConnector( new ExcelConnectorOptions()
            {
                Filename= @"Test\test.xlsx",
                KeyColumnsName = new string[] { "Id:long" },
                Source = "e1.", SheetName="$1"
            });

            connectorExcel.Open();
            if (!Directory.Exists("Output")) Directory.CreateDirectory("Output");

            using (var writer = File.CreateText(@"Output\ExceltConnectorTest.csv"))
            {
                writer.WriteLine(string.Join(",", connectorExcel.Options.HeaderInformation.Select(x => $"\"{x.DisplayColumnName}\"")));
                while (connectorExcel.ReadLine())
                {
                    writer.WriteLine(string.Join(",", connectorExcel.GetData().Select(x => $"\"{x}\"")));
                    
                }
            }
            connectorExcel.Close();
        }
        public static void TestText()
        {
            Console.WriteLine("Start Testing Merger");
            var watch = new System.Diagnostics.Stopwatch();
            long read = 0;
            long fill = 0;
            long write = 0;
            long start = 0;
            watch.Start();
            FileMerger merger = new FileMerger();
            // Add Connector for File 1
            var connector1 = new CSVFileConnector( new CsvConnectorOptions()
            {
                Filename= @"Test\TextFile1.txt",
                KeyColumnsName = new string[] { "id" },
                Source = "f1."
            });

            merger.AddConnector(connector1);
            // Add Connector for File 2
            var connector2 = new CSVFileConnector( new CsvConnectorOptions()
            {
                Filename=@"Test\TextFile2.txt",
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
            using (var writer = File.CreateText(@"Test\Merge_Text.txt"))
            {
                // Write header
                writer.WriteLine(string.Join(";", merger.Columns));
                // Read lines
                while (!merger.EndOfData)
                {
                    start = watch.ElapsedMilliseconds;
                    // Fill Data
                    merger.FillData();
                    fill += watch.ElapsedMilliseconds - start;
                    start = watch.ElapsedMilliseconds;
                    // Write merged data
                    writer.WriteLine(string.Join(";", merger.GetData().Select(x => x.Value)));
                    write += watch.ElapsedMilliseconds - start;
                    start = watch.ElapsedMilliseconds;
                    // Read Next Line
                    merger.ReadLine();
                    read += watch.ElapsedMilliseconds - start;
                }
            }
            watch.Stop();
            merger.Close();
        }
        public static void TestLong()
        {
            Console.WriteLine("Start Testing Merger with long Key");
            var watch = new System.Diagnostics.Stopwatch();
            long read = 0;
            long fill = 0;
            long write = 0;
            long start = 0;
            watch.Start();
            FileMerger merger = new FileMerger();
            // Add Connector for File 1
            var connector1 = new CSVFileConnector( new CsvConnectorOptions()
            {
                Filename= @"Test\LongFile1.txt",
                KeyColumnsName = new string[] { "id:long" },
                Source = "f1."
            });

            merger.AddConnector(connector1);
            // Add Connector for File 2
            var connector2 = new CSVFileConnector(new CsvConnectorOptions()
            {
                Filename=@"Test\LongFile2.txt",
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
            using (var writer = File.CreateText(@"Test\Merge_Long.txt"))
            {
                // Write header
                writer.WriteLine(string.Join(";", merger.Columns));
                // Read lines
                while (!merger.EndOfData)
                {
                    start = watch.ElapsedMilliseconds;
                    // Fill Data
                    merger.FillData();
                    fill += watch.ElapsedMilliseconds - start;
                    start = watch.ElapsedMilliseconds;
                    // Write merged data
                    writer.WriteLine(string.Join(";", merger.GetData().Select(x => x.GetFormattedString())));
                    write += watch.ElapsedMilliseconds - start;
                    start = watch.ElapsedMilliseconds;
                    // Read Next Line
                    merger.ReadLine();
                    read += watch.ElapsedMilliseconds - start;
                }
            }
            watch.Stop();
            //merger.Close();
            
        }
    }
}
