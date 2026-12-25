using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using DataMerger.Connectors.Options;
using DataMerger.Errors;

namespace DataMerger.Connectors
{
    /// <summary>
    /// CSV File connector
    /// </summary>
    public class CSVFileConnector: FileConnector, IDisposable
    {
        #region Private properties
        private StreamReader _Reader;
        private bool _ExternalReader = false;
        private string _Row = "";
        private CsvConnectorOptions _CsvOptions;
        private List<string[]> _Buffer = new List<string[]>();
        private Regex _SplitRegex = null;
        #endregion
        /// <summary>
        /// Connector constructor
        /// </summary>
        /// <param name="filename">Filename</param>
        /// <param name="options">Options</param>
        public CSVFileConnector(CsvConnectorOptions options = null) : base(options)
        {
            _ExternalReader = false;
            _Reader = null;
            _CsvOptions = options as CsvConnectorOptions;
        }

        /// <summary>
        /// Read current line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        public override bool ReadLine()
        {
            if (_Reader == null || _Reader.EndOfStream)
                _Row = null;
            else
                _Row = _Reader.ReadLine();
            if (_Row != null)
            {
                _RowNumber++;
                _Data = Split(_Row);
                LastKey=Key;
                Key.SetValues(_Data);
                if (Key.CompareTo(LastKey) < 0)
                    throw new Errors.BadSortOrderException($"'{Name}' Row {_RowNumber} Key Value {string.Join(",",Key.Columns.Select(x=>x.Value.ToString()))}/{string.Join(",",LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                _EndOfData = (_Row == null);
            }
            else
            {
                LastKey=Key;
                Key=null;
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
            if (_Reader == null || _Reader.EndOfStream)
                _Row = null;
            else
                _Row = await _Reader.ReadLineAsync();
            if (_Row != null)
            {
                _RowNumber++;
                _Data = Split(_Row);
                LastKey=Key;
                Key.SetValues(_Data);
                if (Key.CompareTo(LastKey) < 0)
                    throw new Errors.BadSortOrderException($"'{Name}' Row {_RowNumber} Key Value {string.Join(",", Key.Columns.Select(x => x.Value.ToString()))}/{string.Join(",", LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                _EndOfData = (_Row == null);
            }
            else
            {
                LastKey = Key;
                Key = null;
                _EndOfData = true;
                _Data = null;
            }
            return !_EndOfData;
        }
        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override int ReadChunks(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            string[] data;
            int rowNum = 0;
            if (_Reader == null || _Reader.EndOfStream) return 0;
            if (buffer.Length < chunkLength)
            {
                throw new IndexOutOfRangeException($"Chunk Row buffer length too small");
            }
            
            
            for (int i = 0; i < chunkLength; i++)
            {
                _RowNumber++;
                _Row = _Reader.ReadLine();
                if (!string.IsNullOrEmpty(_Row))
                {
                    data = Split(_Row);
                    buffer[i].Data=data;
                    buffer[i].RawContent = _Row;
                    rowNum++;
                }
                else
                {

                    _EndOfData = true;
                    break;
                }
            }
            return rowNum;

        }

        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override async Task<int> ReadChunksAsync(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            string[] data;
            int rowNum = 0;
            if (_Reader == null || _Reader.EndOfStream) return 0;
            if (buffer.Length < chunkLength)
            {
                throw new IndexOutOfRangeException($"Chunk Row buffer length too small");
            }


            for (int i = 0; i < chunkLength; i++)
            {
                _RowNumber++;
                _Row =await  _Reader.ReadLineAsync();
                if (!string.IsNullOrEmpty(_Row))
                {
                    data = Split(_Row);
                    buffer[i].Data = data;
                    buffer[i].RawContent = _Row;
                    rowNum++;
                }
                else
                {

                    _EndOfData = true;
                    break;
                }
            }
            return rowNum;

        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public override string[][] ReadLines(int rowCount)
        {
            string[] data;
            if (_Reader == null || _Reader.EndOfStream) return null;
            if (_Buffer.Count < rowCount)
            {
                
                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for(int i=0;i<rowCount;i++)
            {
                _RowNumber++;
                _Row = _Reader.ReadLine();
                if (_Row != null)
                {
                    data = Split(_Row);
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
            if (_Reader == null || _Reader.EndOfStream) return null;
            if (_Buffer.Count < rowCount)
            {

                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for (int i = 0; i < rowCount; i++)
            {
                _RowNumber++;
                _Row =await _Reader.ReadLineAsync();
                if (_Row != null)
                {
                    data = Split(_Row);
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
            stream.WriteLine(data);
        }

        /// <summary>
        /// Write data into stream
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public override async Task WriteAsync(StreamWriter stream, string data)
        {
            await stream.WriteLineAsync(data);
        }

        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise</param>
        public override void Open(bool allowSort = true)
        {
            if (allowSort && (_Options as CsvConnectorOptions).Sort && CanSort)
            {
                try
                {
                    Sort();
                }
                catch (Exception ex)
                {
                    throw new SortFileException(ex.Message, ex);
                }
            }


            // If file not open (reader not provided)
            if (_Reader == null)
            {
                _Reader = new StreamReader(FileToOpen());
                _EndOfData = false;
            }
            // Skip n first lines
            if (_Options.Skip>0)
            {
                for(int i=0;i<_Options.Skip;i++)
                {
                    _Reader.ReadLine();
                    _RowNumber++;
                }
            }
            // Process Header
            if (_Options.HasHeader)
            {
                var rawHeader = _Reader.ReadLine();
                if (rawHeader == null)
                    throw new FormatException($"No Header found, file is empty");
                var header = Split(rawHeader);
                _RowNumber++;
                SetHeader(header,rawHeader);
            }
            SetKeyValues();
        }


        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise</param>
        public override async Task OpenAsync(bool allowSort = true)
        {
            if (allowSort && (_Options as CsvConnectorOptions).Sort && CanSort)
            {
                try
                {
                    Sort();
                }
                catch (Exception ex)
                {
                    throw new SortFileException(ex.Message, ex);
                }
            }

            // If file not open (reader not provided)
            if (_Reader == null)
            {
                _Reader = new StreamReader(FileToOpen());
                _EndOfData = false;
            }
            // Skip n first lines
            if (_Options.Skip > 0)
            {
                for (int i = 0; i < _Options.Skip; i++)
                {
                    await _Reader.ReadLineAsync();
                    _RowNumber++;
                }
            }
            // Process Header
            if (_Options.HasHeader)
            {
                var rawHeader =await  _Reader.ReadLineAsync();
                if (rawHeader == null)
                    throw new FormatException($"No Header found, file is empty");
                var header = Split(rawHeader);
                _RowNumber++;
                SetHeader(header, rawHeader);
            }
            SetKeyValues();
        }
        /// <summary>
        /// Close file
        /// </summary>
        public override void Close()
        {
            if (!_ExternalReader && _Reader!=null)
            {
                _Reader.Close();
            }
            _Reader = null;
            base.Close();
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
        /// Split Row data according to specified format
        /// </summary>
        /// <param name="row">row string</param>
        /// <returns>string Array with splitted data</returns>
        private string[] Split(string row)
        {
            string[] data;
            if (_CsvOptions.Quoted)
            {
                // $"{Options.Delimiter}(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"
                if (_SplitRegex == null)
                    _SplitRegex = new Regex($"{_CsvOptions.Delimiter}(?=(?:[^{_CsvOptions.Quote}]*{_CsvOptions.Quote}[^{_CsvOptions.Quote}]*{_CsvOptions.Quote})*[^{_CsvOptions.Quote}]*$)");
                data = _SplitRegex.Split(row).Select(x=>x.Trim(_CsvOptions.Quote)).ToArray();
            }
            else
                data= row.Split(_CsvOptions.Delimiter);

            if (data.Length < Options.HeaderInformation.Length)
                throw new FormatException($"The line has not the good number of columns ({data.Length} found and {Options.ColumnCount} expected)");

            return data;

        }
        /// <summary>
        /// Clone Connector
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>Cloned Connector</returns>
        public override IMergerConnector Clone(string filename, bool forSort = false)
        {
            CsvConnectorOptions options = _CsvOptions.Clone(null,forSort) as CsvConnectorOptions;
            options.Filename= filename;
            var newObj = new CSVFileConnector( options as CsvConnectorOptions);
            
            options.SetConnector(newObj,forSort);
            
            return newObj;
        }

        

        /// <summary>
        /// Define if this connector can be sorted.
        /// return true if can be sorted using Sort function, false otherwise
        /// </summary>
        public override bool CanSort { get { return true; } }


        public new void Dispose()
        {
            Close();
        }
    }
}
