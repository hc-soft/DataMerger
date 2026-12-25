using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace DataMerger.Connectors.ExcelXML
{
    /// <summary>
    /// Manage Excel Sheet
    /// </summary>
    public class ExcelSheet : IEnumerable<string[]>, IEnumerator<string[]>,IDisposable
    {
        private string _Name;
        private int _Id;
        private string _RId;
        private ExcelWorkbook _Workbook;
        
        private List<string[]> _Data = null;
        XmlReader _Reader = null;
        private string[] _Current = null;
        private int _CurrentRowNumber = 0;
        private int _RowCount=-1;
        private int _ColumnCount = -1;
        private string _Target;
        private string _RowContent = "";
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="node">XMl node with Sheet information</param>
        /// <param name="wb">Parent Workbook</param>
        public ExcelSheet(XmlElement node, ExcelWorkbook wb)
        {
            _Name = node.Attributes["name"].Value;
            _Id = int.Parse(node.Attributes["sheetId"].Value);
            _RId = node.Attributes["r:id"].Value;
            _Workbook = wb;
            _Target = _Workbook.GetSheetTarget(_RId);
        }
        /// <summary>
        /// Get Sheet name
        /// </summary>
        public string Name { get { return _Name; } }
        /// <summary>
        /// Get Sheet ID
        /// </summary>
        public int Id {  get { return _Id; } }
        /// <summary>
        /// Get Sheet XML file index
        /// </summary>
        public string RId {  get { return _RId; } }
        /// <summary>
        /// Get XML file containing Sheet Data
        /// </summary>
        private string Filename { get { return _Target;  } }

        private int ConvertColumn(string columnLetter)
        {
            int r = 0;
            int m = 1;
            for (int i=columnLetter.Length-1;i>=0;i--)
            {
                r+= (columnLetter[i] - 'A') * m;
                m*=10;
            }
            return r+1;
        }

        /// <summary>
        /// Open Sheet data
        /// </summary>
        private void OpenSheet()
        {
            _CurrentRowNumber = 0;
            _Reader = _Workbook.OpenReader(_Target);
            
            _Reader.ReadStartElement("worksheet");
            while (!_Reader.EOF && _Reader.Name!="sheetData" )
            {
                if (_Reader.Name=="dimension")
                {
                    
                    var range = _Reader.GetAttribute("ref");
                    var regex = new Regex(@"(?<mincol>([A-Z]+))(?<minrow>(\d+)):(?<maxcol>([A-Z]+))(?<maxrow>(\d+))|(?<maxcol>([A-Z]+))(?<maxrow>(\d+))");
                    var m = regex.Match(range);
                    if (m.Success)
                    {
                        _RowCount = int.Parse("0"+m.Groups["maxrow"].Value);
                        _ColumnCount = ConvertColumn( m.Groups["maxcol"].Value);
                    }
                }
                _Reader.Read();
            }
            if (!_Reader.EOF) _Reader.ReadStartElement("sheetData");

        }
        /// <summary>
        /// Get column index from a cell reference (ex : "C12" -> 2)
        /// </summary>
        /// <param name="reference">Cell reference</param>
        /// <param name="defaultIndex">Index to use if there is no reference</param>
        /// <returns>Column index (0-based)</returns>
        private static int GetColumnIndex(string reference, int defaultIndex)
        {
            if (string.IsNullOrEmpty(reference)) return defaultIndex;
            int index = 0;
            foreach (var c in reference.ToUpperInvariant())
            {
                if (c < 'A' || c > 'Z') break;
                index = index * 26 + (c - 'A' + 1);
            }
            return index - 1;
        }

        /// <summary>
        /// Read a line
        /// </summary>
        /// <returns>return string array or null</returns>
        public string[] ReadLine()
        {
            _RowContent = "";
            if (_Reader == null) OpenSheet();
            if (_Reader.EOF) return null;
            if (_Reader.NodeType == XmlNodeType.EndElement && _Reader.Name == "sheetData") return null;
            _Reader.ReadStartElement("row");

            //_RowContent = _Reader.ReadInnerXml();

            _CurrentRowNumber++;
            int i = 0, sId;
            string v;
            string t="";
            string[] rowData = new string[_ColumnCount];
            while (!_Reader.EOF)
            {
                if (_Reader.NodeType == XmlNodeType.Element)
                {

                    switch (_Reader.Name)
                    {
                        case "c":
                            t = _Reader.GetAttribute("t");
                            i = GetColumnIndex(_Reader.GetAttribute("r"), i);  // Empty cells are not always in the file

                            break;
                        case "v":
                            v = _Reader.ReadElementContentAsString();
                            if (t == "s")
                            {
                                sId = int.Parse(v);
                                rowData[i]=_Workbook.GetSharedString(sId);
                            }
                            else
                            {
                                rowData[i]=v;
                            }
                            i++;
                            break;


                    }
                
                }
                else if (_Reader.NodeType == XmlNodeType.EndElement )
                {
                    switch(_Reader.Name)
                    {
                        case "row":
                            _Reader.Read();
                            
                            _Current= rowData;
                            return _Current;
                        case "c":
                            
                            break;
                        default:
                
                            break;
                    }
                    
                }
                
                _Reader.Read();
                    

            }
            return null;
        
        }

        /// <summary>
        /// Read a line
        /// </summary>
        /// <returns>return string array or null</returns>
        public async Task<string[]> ReadLineAsync()
        {
            _RowContent = "";
            if (_Reader == null) OpenSheet();
            if (_Reader.EOF) return null;
            if (_Reader.NodeType == XmlNodeType.EndElement && _Reader.Name == "sheetData") return null;
            _Reader.ReadStartElement("row");

            //_RowContent = _Reader.ReadInnerXml();

            _CurrentRowNumber++;
            int i = 0, sId;
            string v;
            string t = "";
            string[] rowData = new string[_ColumnCount];
            while (!_Reader.EOF)
            {
                if (_Reader.NodeType == XmlNodeType.Element)
                {

                    switch (_Reader.Name)
                    {
                        case "c":
                            t = _Reader.GetAttribute("t");
                            i = GetColumnIndex(_Reader.GetAttribute("r"), i);  // Empty cells are not always in the file

                            break;
                        case "v":
                            v = _Reader.ReadElementContentAsString();
                            if (t == "s")
                            {
                                sId = int.Parse(v);
                                rowData[i] = _Workbook.GetSharedString(sId);
                            }
                            else
                            {
                                rowData[i] = v;
                            }
                            i++;
                            break;


                    }

                }
                else if (_Reader.NodeType == XmlNodeType.EndElement)
                {
                    switch (_Reader.Name)
                    {
                        case "row":
                            _Reader.Read();

                            _Current = rowData;
                            return _Current;
                        case "c":

                            break;
                        default:

                            break;
                    }

                }

                await _Reader.ReadAsync();


            }
            return null;

        }

        /// <summary>
        /// Load Sheet data
        /// </summary>
        private void ReadSheet ()
        {
            string[] rowData;
            int sId;

            if (_Data != null) return;
            _Data = new List<string[]>();
            var xml = _Workbook.OpenXml(Filename);
            if (xml != null)
            {
                var worksheet = xml["worksheet"];
                var cols = worksheet["cols"];
                string v;
                
                int i = 0;
                var data = worksheet["sheetData"];
                foreach(XmlNode row in data.ChildNodes)
                {
                    i = 0;

                    rowData = new string[row.ChildNodes.Count];
                    if (row.ChildNodes.Count > _ColumnCount) _ColumnCount = row.ChildNodes.Count;
                    foreach (XmlNode cell in row.ChildNodes)
                    {
                        v = cell["v"] != null ? cell["v"].FirstChild.InnerText : "";
                        if (cell.Attributes["t"]!=null && cell.Attributes["t"].Value == "s" && v!="")
                        {
                            sId = int.Parse(v);
                            rowData[i] = _Workbook.GetSharedString(sId);
                        }
                        else
                        {
                            rowData[i] = v;
                        }
                        i++;
                    }
                    _Data.Add(rowData);
                }
            }
            _RowCount = _Data.Count;
        } 
        /// <summary>
        /// Display sheet information
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{Id}-{Name}";
        }
        /// <summary>
        /// Get Enumerator for Rows of the sheet
        /// </summary>
        /// <returns>IEnumerator</returns>
        public IEnumerator<string[]> GetEnumerator()
        {
            return this;
        }
        /// <summary>
        /// Get Enumerator for Rows of the sheet
        /// </summary>
        /// <returns>IEnumerator</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this;
        }
        /// <summary>
        /// Move to next row
        /// </summary>
        /// <returns>true if row found false otherwise</returns>
        public bool MoveNext()
        {
            _Current = ReadLine() ;
            return _Current != null;
        }
        /// <summary>
        /// Reset Enumerator (re-open sheet data)
        /// </summary>
        public void Reset()
        {
            OpenSheet();
        }
        public void Close()
        {
            if (_Reader != null) _Reader.Close();
            _Reader = null;
            _Data = null;
        }
        /// <summary>
        /// Dispose object, close streams
        /// </summary>
        public void Dispose()
        {
            Close();
        }
        /// <summary>
        /// Get Rows (Array)
        /// </summary>
        public string[][] Rows {  get { ReadSheet();  return _Data.ToArray(); } }
        /// <summary>
        /// Get current row
        /// </summary>
        public string[] Current { get { return _Current; } }
        /// <summary>
        /// Get current row
        /// </summary>
        object IEnumerator.Current { get { return _Current; } }
        /// <summary>
        /// Get Column content as String
        /// </summary>
        /// <param name="index">Index of the column</param>
        /// <returns>Column content</returns>
        public string GetString(int index)
        {
            if (_Current != null)
            {
                return _Current[index];
            }
            else
                return null;
        }
        /// <summary>
        /// Get Column content as Int32
        /// </summary>
        /// <param name="index">Index of the column</param>
        /// <returns>Column content</returns>
        public int GetInt32(int index)
        {
            if (_Current != null)
            {
                return int.Parse (_Current[index]);
            }
            else
                throw new EndOfStreamException($"No current line");
        }
        /// <summary>
        /// Get Column content as Int64
        /// </summary>
        /// <param name="index">Index of the column</param>
        /// <returns>Column content</returns>
        public long GetInt64(int index)
        {
            if (_Current != null)
            {
                return long.Parse(_Current[index]);
            }
            else
                throw new EndOfStreamException($"No current line");
        }
        /// <summary>
        /// Get Column count
        /// </summary>
        public int ColumnCount {  get { if (_ColumnCount < 0) throw new EndOfStreamException($"Sheet not opened"); else return _ColumnCount; } }
        /// <summary>
        /// Get Row count
        /// </summary>
        public int RowCount { get { if (_RowCount < 0) throw new EndOfStreamException($"Sheet not opened"); else return _RowCount; } }
    }
}
