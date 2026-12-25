using DataMerger.Connectors.Options;
using DataMerger.Connectors;
using NUnit.Framework;
using System;
using System.Collections.Generic;

using System.Text;
using System.Threading.Tasks;
using DataMerger.Errors;

namespace DataMerger.Test
{
    public class OptionsTest
    {
        [Test(Description = "Load Options from json")]
        public void LoadListFromJsonTest()
        {
            var options = ConnectorOptions.ListFromJson(@"[{
                ""Type"":""Fixed"",
                ""Filename"":""Test\\FixedTextFile1.txt"",
                ""KeyColumnsName"" : [ ""id"" ],
                ""Header"" : [ ""id(0:4)"", ""name(4:10)"" ],
                ""HasHeader"" : false,
                ""Source"" : ""fixed.""
            },
            {
                ""Type"": ""Csv"",
                ""Filename"" : ""Test\\LongFile1.txt"",
                ""KeyColumnsName"" : [ ""id:long"" ],
                ""Source"" : ""f1."",
                ""Delimiter"" : "";""
            }]");
            Assert.AreEqual(2, options.Length);
            Assert.IsInstanceOf<FixedWidthConnectorOptions>(options[0]);
            Assert.IsInstanceOf<CsvConnectorOptions>(options[1]);
            Assert.AreEqual("f1.", options[1].Source);
        }


        [Test(Description = "Load Options from json")]
        public void LoadListFromJsonWithErrorTest()
        {
            Assert.Throws<BadTypeException>(() => ConnectorOptions.ListFromJson(@"[{
                ""Type"":""Fixed"",
                ""Filename"":""Test\\FixedTextFile1.txt"",
                ""KeyColumnsName"" : [ ""id"" ],
                ""Header"" : [ ""id(0:4)"", ""name(4:10)"" ],
                ""HasHeader"" : false,
                ""Source"" : ""fixed.""
            },
            {
                ""Filename"" : ""Test\\LongFile1.txt"",
                ""KeyColumnsName"" : [ ""id:long"" ],
                ""Source"" : ""f1."",
                ""Delimiter"" : "";""
            }]"));
        }
    }
}
