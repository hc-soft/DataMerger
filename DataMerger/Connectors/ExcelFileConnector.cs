using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using DataMerger.Connectors.ExcelXML;
using DataMerger.Connectors.Options;


namespace DataMerger.Connectors
{
    /// <summary>
    /// EXCEL File connector (xlsx)
    /// </summary>
    public class ExcelFileConnector: FileConnector
    {
        #region Private properties
        private StreamReader _Reader;
        private ExcelWorkbook _Workbook = null;
        private ExcelSheet _Sheet = null;

        private bool _ExternalReader = false;
       
        private List<string[]> _Buffer = new List<string[]>();
        
        #endregion
        /// <summary>
        /// Connector constructor
        /// </summary>
        /// <param name="filename">Filename</param>
        /// <param name="options">Options</param>
        public ExcelFileConnector(ExcelConnectorOptions options = null) : base( options)
        {
            _ExternalReader = false;
            _Reader = null;
        }


        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override int ReadChunks(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            throw new NotImplementedException($"ExcelFileConnector has no Sort function");
        }

        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override async Task<int> ReadChunksAsync(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            throw new NotImplementedException($"ExcelFileConnector has no Sort function");
        }

        /// <summary>
        /// Read current line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        public override bool ReadLine()
        {
            string[] row = null;
            
            if (!_EndOfData)
                row = _Sheet.ReadLine();
            if (row != null)
            {
                _RowNumber++;
                _Data = row;
                // If Key is defined
                if (Key != null)
                {
                    LastKey = Key;
                    Key.SetValues(_Data);
                    if (Key.CompareTo(LastKey) < 0)
                        throw new Errors.BadSortOrderException($"'{_Filename}' Row {_RowNumber} Key Value {string.Join(",", Key.Columns.Select(x => x.Value.ToString()))}/{string.Join(",", LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                }
                _EndOfData = (row == null);
            }
            else
            {
                if (Key != null)
                {
                    LastKey = Key;
                    Key.SetFromKey(null);
                }
                _EndOfData = true;
                _Data = null;
            }
            return !_EndOfData;
        }

        /// <summary>
        /// Read current line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        public override async Task<bool> ReadLineAsync()
        {
            string[] row = null;
            if (!_EndOfData) 
                row = await _Sheet.ReadLineAsync();
            if (row != null)
            {
                _RowNumber++;
                _Data = row;
                // If Key is defined
                if (Key != null)
                {
                    LastKey = Key;
                    Key.SetValues(_Data);
                    if (Key.CompareTo(LastKey) < 0)
                        throw new Errors.BadSortOrderException($"Row {_RowNumber} Key Value {string.Join(",", Key.Columns.Select(x => x.Value.ToString()))}/{string.Join(",", LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                }
                _EndOfData = false;
            }
            else
            {
                if (Key != null)
                {
                    LastKey = Key;
                    Key.SetFromKey(null);
                }
                _EndOfData = true;
                _Data = null;
            }
            return !_EndOfData;
        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public override string[][] ReadLines(int rowCount)
        {
            string[] data;
            if (_EndOfData) return null;
            if (_Buffer.Count < rowCount)
            {
                
                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for(int i=0;i<rowCount;i++)
            {
                _RowNumber++;
                var row = _Sheet.ReadLine();
                if (row != null)
                {
                    data = row;
                    _Buffer.Add (data);
                    
                }
                else
                {
                    
                    _EndOfData = true;
                    break;
                }
            }
            return _Buffer.ToArray();
            
        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public override async Task<string[][]> ReadLinesAsync(int rowCount)
        {
            string[] data;
            if (_EndOfData) return null;
            if (_Buffer.Count < rowCount)
            {

                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for (int i = 0; i < rowCount; i++)
            {
                _RowNumber++;
                var row = await _Sheet.ReadLineAsync();
                if (row != null)
                {
                    data = row;
                    _Buffer.Add(data);

                }
                else
                {

                    _EndOfData = true;
                    break;
                }
            }
            return _Buffer.ToArray();

        }

        /// <summary>
        /// Write data into stream
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public override void Write(StreamWriter stream, string data)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Write data into stream
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public override async Task WriteAsync(StreamWriter stream, string data)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">Allow to Sort File (not used for excel)</param>
        public override void Open(bool allowSort=true)
        {
            _Workbook = new ExcelWorkbook();
            // If file not open (reader not provided)
            if (_Reader == null)
                _Workbook.Open(FileToOpen(), FileMode.Open);
            else
                _Workbook.Open(_Reader.BaseStream, _Filename, FileMode.Open);
            _EndOfData = false;
            string sheetName = (_Options as ExcelConnectorOptions).SheetName;
            if (sheetName == "") sheetName = "$1";
            _Sheet = _Workbook.GetSheet(sheetName);

            // Skip n first lines
            if (_Options.Skip>0)
            {
                for(int i=0;i<_Options.Skip;i++)
                {
                    _Sheet.ReadLine();
                    _RowNumber++;
                }
            }
            // Process Header
            if (_Options.HasHeader)
            {

                var header = _Sheet.ReadLine();
                _RowNumber++;
                int colIndex = 0;
                SetHeader(header.Select(x => { colIndex++; return x == null ? $"Column{colIndex}" : x; }).ToArray(),"");
            }
            SetKeyValues();
        }

        /// <summary>
        /// Open file
        /// </summary>
        public override async Task OpenAsync(bool allowSort = true)
        {
            _Workbook = new ExcelWorkbook();
            // If file not open (reader not provided)
            if (_Reader == null)
                _Workbook.Open(FileToOpen(), FileMode.Open);
            else
                _Workbook.Open(_Reader.BaseStream, _Filename, FileMode.Open);
            _EndOfData = false;
            string sheetName = (_Options as ExcelConnectorOptions).SheetName;
            if (sheetName == "") sheetName = "$1";
            _Sheet = _Workbook.GetSheet(sheetName);

            // Skip n first lines
            if (_Options.Skip > 0)
            {
                for (int i = 0; i < _Options.Skip; i++)
                {
                    await _Sheet.ReadLineAsync();
                    _RowNumber++;
                }
            }
            // Process Header
            if (_Options.HasHeader)
            {

                var header = await _Sheet.ReadLineAsync();
                _RowNumber++;
                int colIndex = 0;
                SetHeader(header.Select(x => { colIndex++; return x == null ? $"Column{colIndex}" : x; }).ToArray(), "");
            }
            SetKeyValues();
        }


        /// <summary>
        /// Close file
        /// </summary>
        public override void Close()
        {
            if (_Sheet != null) _Sheet.Close();
            if (_Workbook != null) _Workbook.Close();
            if (!_ExternalReader && _Reader!=null) _Reader.Close();
            _Reader = null;
        }
        /// <summary>
        /// Get data of current line
        /// </summary>
        /// <returns>Data of current row</returns>
        public override string[] GetData()
        {
            return _Data;
        }
        /// <summary>
        /// Define if this connector can be sorted.
        /// return true if can be sorted using Sort function, false otherwise
        /// </summary>
        public override bool CanSort { get { return false; } }


        public new void Dispose()
        {
            Close();
        }
    }
}
