using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Resources;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace DataMerger.Connectors.ExcelXML
{
    /// <summary>
    /// Manage Excel File reader
    /// </summary>
    public class ExcelWorkbook
    {
        private string _Filename = "";
        private ZipArchive _Container = null;
        private Stream _Stream = null;
        private Dictionary<string, ExcelSheet> _Sheets = new Dictionary<string, ExcelSheet>();
        private List<string> _SharedStrings = null;
        private string _Creator = "";
        private string _ModifiedBy = "";
        private DateTime _CreationDate;
        private DateTime _ModificationDate;
        
        
        private Dictionary<string, string> _SheetsRelationship = new Dictionary<string, string>();
        private string _SharedStringsTarget = "";
        /// <summary>
        /// Open excel file
        /// </summary>
        /// <param name="filename">Filename</param>
        /// <param name="mode">Mode (only Open is supported</param>
        public void Open(string filename, FileMode mode = FileMode.Open)
        {
            var stream = File.OpenRead(filename);
            Open(stream, filename, mode);
        }
        /// <summary>
        /// Open excel file
        /// </summary>
        /// <param name="filename">Filename</param>
        /// <param name="mode">Mode (only Open is supported</param>
        public void Open(Stream filestream,  string filename, FileMode mode= FileMode.Open)
        {
            if (mode != FileMode.Open) throw new ArgumentException($"Mode {mode.ToString()} is not suppoerted. Only Open mode allowed with this version");
            _Filename = filename;
            _Stream = filestream;
            try
            {
                _Container = new ZipArchive(_Stream, mode: System.IO.Compression.ZipArchiveMode.Read);
            }
            catch(Exception err)
            {
                throw new FormatException($"File '{filename}' is not a valid Excel (XLSX) file",err);
            }
            ReadRelationships();
            ReadWorkbook();
            ReadCoreProperties();
        }
        private string GetType(string fullType)
        {
            var p = fullType.Split('/');
            return p[p.Length - 1];
        }
        private void ReadRelationships()
        {
            var xml = OpenXml("xl/_rels/workbook.xml.rels");
            string type = "";
            string rId = "";
            string target = "";
            if (xml != null)
            {
                var relationships = xml["Relationships"];
                foreach(XmlNode relationship in relationships.ChildNodes)
                {
                    
                    if (relationship.NodeType== XmlNodeType.Element)
                    {
                        var relationshipElement = relationship as XmlElement;
                        rId = relationshipElement.GetAttribute("Id");
                        type= GetType(relationshipElement.GetAttribute("Type"));
                        target = relationshipElement.GetAttribute("Target");
                        switch(type)
                        {
                            case "sharedStrings":
                                _SharedStringsTarget = target;
                                break;
                            case "worksheet":
                                _SheetsRelationship.Add(rId, target);
                                break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Read Workbook information from file xl/workbook.xml
        /// </summary>
        private void ReadWorkbook()
        {
            var xml = OpenXml("xl/workbook.xml");
            if (xml != null)
            {
                var workbookNode = xml["workbook"];
                var fileVersionNode = workbookNode["fileVersion"];
                var sheetsNode = workbookNode["sheets"];
                foreach(var sheetNode in sheetsNode.ChildNodes)
                {
                    var sheetElement = sheetNode as XmlElement;
                    if (sheetElement != null)
                    {
                        var sheet = new ExcelSheet(sheetElement,this);
                        _Sheets.Add(sheet.Name, sheet);
                    }
                }
            }
        }
        public string GetSheetTarget(string rId)
        {
            return $"xl/" + _SheetsRelationship[rId];
        }
        /// <summary>
        /// Read Workbook information from file xl/workbook.xml
        /// </summary>
        private void ReadCoreProperties()
        {
            var xml = OpenXml("docProps/core.xml");
            if (xml != null)
            {
                var properties = xml["cp:coreProperties"];
                foreach (XmlNode property in properties.ChildNodes)
                {
                    if (property.NodeType == XmlNodeType.Element)
                    {
                        var propertyElement = property as XmlElement;
                        switch(propertyElement.Name)
                        {
                            case "dc:creator":
                                _Creator = propertyElement.InnerText;
                                break;
                            case "cp:lastModifiedBy":
                                _ModifiedBy = propertyElement.InnerText;
                                break;
                            case "dcterms:created":
                                _CreationDate = DateTime.ParseExact(propertyElement.InnerText, "yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture);
                                break;
                            case "dcterms:modified":
                                _ModificationDate = DateTime.ParseExact(propertyElement.InnerText, "yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture);
                                break;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Load Shared string from xl/sharedStrings.xml
        /// </summary>
        private void ReadSharedStrings()
        {
            if (_SharedStrings == null)
            {
                _SharedStrings = new List<string>();
                var reader = OpenReader("xl/"+_SharedStringsTarget);
                reader.ReadStartElement("sst");
                reader.Read();
                while (!reader.EOF && reader.Name!="sst")
                {
                    if (reader.NodeType== XmlNodeType.Element && reader.Name=="t")
                        _SharedStrings.Add(reader.ReadElementContentAsString());
                    reader.Read();
                }
            }
        }

        /// <summary>
        /// Get Shared string from his index
        /// </summary>
        /// <param name="index">Index of shared string</param>
        /// <returns>Shared String</returns>
        public string GetSharedString(int index)
        {
            ReadSharedStrings();
            return _SharedStrings[index];
        }
        /// <summary>
        /// Open XML Reader for file
        /// </summary>
        /// <param name="name">File in xlsx zip</param>
        /// <returns>XMLReader or null</returns>
        public XmlReader OpenReader(string name)
        {
            Stream stream;
            if (_Container != null)
            {
                var workbook = _Container.GetEntry(name);
                stream = workbook.Open();
                return XmlReader.Create(new StreamReader(stream));
            }
            return null;
            
        }
       /// <summary>
       /// Open file from archive and load it as XMLDocument
       /// </summary>
       /// <param name="name">filename</param>
       /// <returns>XMLDocument</returns>
        public XmlDocument OpenXml (string name)
        {
            Stream stream;
            if (_Container != null)
            {
                var workbook = _Container.GetEntry(name);
                var xml = new XmlDocument();
                stream = workbook.Open();
                xml.Load(stream);
                stream.Close();
                return xml;
            }
            return null;
        }
        /// <summary>
        /// Get Sheets
        /// </summary>
        public ExcelSheet[] Sheets {  get { return _Sheets.Values.OrderBy(x => x.Id).ToArray(); } }
        /// <summary>
        /// Get Sheet from name
        /// </summary>
        /// <param name="name">Name of the sheet</param>
        /// <returns>Sheet object or null</returns>
        public ExcelSheet GetSheet(string name)
        {
            var sheetNameRegex = new Regex(@"\$(?<index>(\d+))");
            var m = sheetNameRegex.Match(name);
            if (m.Success)
            {
                int index = int.Parse("0" + m.Groups["index"].Value);
                if (index > 0 && index <= _Sheets.Count)
                    return Sheets[index - 1];
                else
                    throw new IndexOutOfRangeException($"Sheet number {index} doesn't exists");
            }
            else 
                return _Sheets.Values.FirstOrDefault(x => string.Compare(x.Name, name, true)==0);
        }
        /// <summary>
        /// Get Creator name
        /// </summary>
        public string Creator => _Creator;
        /// <summary>
        /// Get name of last people who have modified the document
        /// </summary>
        public string ModifiedBy => _ModifiedBy;
        /// <summary>
        /// Get Creation Date and time
        /// </summary>
        public DateTime CreationDate => _CreationDate;
        /// <summary>
        /// Get modification Date and time
        /// </summary>
        public DateTime ModificationDate => _ModificationDate;
        /// <summary>
        /// Close Excel File
        /// </summary>
        public void Close()
        {
            if (_Container != null)
                _Container = null;
            if (_Stream != null) _Stream.Close();
            _Stream = null;
        }
    }
}
