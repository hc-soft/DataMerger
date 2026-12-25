using DataMerger.Connectors.Options;
using DataMerger.Connectors;
using NUnit.Framework;
using System;
using System.Collections.Generic;

using System.Text;
using System.Threading.Tasks;

namespace DataMerger.Test
{
    public class ConnectorTest
    {
        [Test(Description = "Test CSV Connector")]
        public void CsvConnectorTest()
        {
            // Add Connector for File 1
            var connector = new CSVFileConnector(new CsvConnectorOptions
            {
                Filename = @"Test\LongFile1.txt",
                KeyColumnsName = new string[] { "id:long" },
                Source = "f1.",
                Delimiter=';'
            });

            connector.Open();
            
            string[] columns = new string[] { "id", "name" };
            for(int i=0;i< columns.Length;i++)
            {
                Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
            }

            while(!connector.EndOfData)
            {
                connector.ReadLine();
            }

        }

        [Test(Description = "Test CSV Connector with Sort")]
        public void CsvConnectorWithSortTest()
        {
            // Add Connector for File 1
            using (var connector = new CSVFileConnector(new CsvConnectorOptions
            {
                Filename = @"Test\LongFile1ns.txt",
                KeyColumnsName = new string[] { "id:long" },
                Source = "f1.",
                Delimiter = ';',
                Sort = true
            }))
            {

                connector.Open();

                string[] columns = new string[] { "id", "name" };
                for (int i = 0; i < columns.Length; i++)
                {
                    Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
                }

                while (connector.ReadLine())
                {
                    TestContext.WriteLine(string.Join("|", connector.GetData()));

                }
            }
            //connector.Close();
        }


        [Test(Description = "Test CSV Connector with Sort on String")]
        public void CsvConnectorWithSortStringTest()
        {
            // Add Connector for File 1
            using (var connector = new CSVFileConnector(new CsvConnectorOptions
            {
                Filename = @"Test\TextFile1ns.txt",
                KeyColumnsName = new string[] { "id" },
                Source = "f1.",
                Delimiter = ';',
                Sort = true
            }))
            {

                connector.Open();

                string[] columns = new string[] { "id", "name" };
                for (int i = 0; i < columns.Length; i++)
                {
                    Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
                }

                while (connector.ReadLine())
                {
                    TestContext.WriteLine(string.Join("|", connector.GetData()));

                }
            }
            //connector.Close();
        }

        [Test(Description = "Test CSV Connector from Json")]
        public void CsvConnectorFromJsonTest()
        {
            // Add Connector for File 1
            var connectorOptions = ConnectorOptions.ListFromJson(
            @"[{
                ""Type"" : ""Csv"",
                ""Filename"" : ""Test\\LongFile1.txt"",
                ""KeyColumnsName"":[ ""id:long"" ],
                ""Source"": ""f1."",
                ""Delimiter"": "";""
            },
            {
                ""Type"": ""Csv"",
                ""Filename"": ""Test\\TextFile2.txt"",
                    ""KeyColumnsName"": [ ""id"" ],
                    ""Source"" : ""f2."",
                    ""Delimiter"": "","",
                    ""Quoted"" : true,
                    ""Quote"" : ""'""
            }]");

            foreach (var option in connectorOptions)
            {

                var connector = BaseConnector.Create(option);

                connector.Open();
                TestContext.WriteLine($"{connector}");
                string[] columns = new string[] { "id", "name" };
                for (int i = 0; i < columns.Length; i++)
                {
                    Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
                }

                while (!connector.EndOfData)
                {
                    connector.ReadLine();
                }
            }
        }

        [Test(Description = "Test CSV Connector Async")]
        public async Task CsvConnectorTestAsync()
        {
            // Add Connector for File 1
            var connector = new CSVFileConnector(new CsvConnectorOptions
            {
                Filename = @"Test\LongFile1.txt",
                KeyColumnsName = new string[] { "id:long" },
                Source = "f1.",
                Delimiter = ';'
            });

            await connector.OpenAsync();

            string[] columns = new string[] { "id", "name" };
            for (int i = 0; i < columns.Length; i++)
            {
                Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
            }

            while (!connector.EndOfData)
            {
                await connector.ReadLineAsync();
            }

        }


        [Test(Description = "Test Fixed Column Connector")]
        public void FixedConnectorTest()
        {
            // Add Connector for File 1
            var connector = new FixedWidthFileConnector(new FixedWidthConnectorOptions()
            {
                Filename = @"Test\FixedTextFile1.txt",
                KeyColumnsName = new string[] { "id" },
                Header = new string[] { "id(0:4)", "name(4:10)" },
                HasHeader = false,
                Source = "fixed."
            });

            connector.Open();

            string[] columns = new string[] { "id", "name" };
            for (int i = 0; i < columns.Length; i++)
            {
                Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
            }

            while (!connector.EndOfData)
            {
                connector.ReadLine();
            }

        }

        [Test(Description = "Test MSSQL Connector")]
        public void MsSqlConnectorTest()
        {
            var connectionString = Environment.GetEnvironmentVariable("DATAMERGER_TEST_SQL_CONNECTION_STRING");
            if (string.IsNullOrEmpty(connectionString)) Assert.Ignore("Integration test skipped, set DATAMERGER_TEST_SQL_CONNECTION_STRING");
            // Add Connector for File 1
            using (var connector = new SqlConnector(new SqlConnectorOptions
            {
                DatabaseType = SqlConnectorOptions.DatabaseTypes.MSSQL,
                ConnectionString = connectionString,
                CommandText = "Select * FROM DataMergerTest ORDER BY id",
                KeyColumnsName = new string[] { "id:long" },
                Source = "f1.",

            }))
            { 
                connector.Open();

                string[] columns = new string[] { "id", "name" };
                for (int i = 0; i < columns.Length; i++)
                {
                    Assert.AreEqual(columns[i], connector.Columns[i].ColumnName, "Bad column header");
                }

                while (!connector.EndOfData)
                {
                    connector.ReadLine();
                }
            }

        }

        
    }
}
