using DataMerger.KeyManagement;
using System;
using System.Collections.Generic;
using System.IO;
using DataMerger.Connectors.Options;
using System.Linq;
using System.Threading.Tasks;


namespace DataMerger.Connectors
{


    /// <summary>
    /// Base class for connector
    /// </summary>
    public class BaseConnector : IMergerConnector, IDisposable
    {
        protected bool _EndOfData = false;
        protected FileMerger _Merger = null;
        protected Dictionary<string, string> _Default = new Dictionary<string, string>();
        protected Key _Key;
        protected string[] _Data = null;
        protected Key _PreviousKey;
        protected int _RowNumber = 0;
        protected ConnectorOptions _Options = new ConnectorOptions();
        protected string _RawHeader = "";


        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="options">Options</param>
        public BaseConnector(ConnectorOptions options=null)
        {
            SetOptions(options);
            
        }

        /// <summary>
        /// Get or Set Connector Index
        /// </summary>
        public int Index { get; set; } = -1;

        /// <summary>
        /// Get or Set Connector Logical Name
        /// </summary>
        public virtual string Name { 
            get 
            {
                var name = _Options.Name;
                if (name==null) name= $"#{Index}";
                return name;
            } 
            set
            {
                _Options.Name = value;  
            }
        }

        /// <summary>
        /// Set Option to object
        /// </summary>
        /// <param name="options">Options</param>
        /// <exception cref="ArgumentException"></exception>
        private void SetOptions( ConnectorOptions options )
        {
            if (options != null)
            {
                _Options = options;
            }
            else
                _Options = new ConnectorOptions();

            _Options.SetConnector(this);

            if (!_Options.HasHeader)
            {
                if (_Options.Header == null)
                    throw new ArgumentException($"HasHeader is false but Header was not provided");
            }


        }

        /// <summary>
        /// Return true if this is a File connector, false otherwise
        /// </summary>
        public virtual bool IsFile => false;

        /// <summary>
        /// Get Options of the connector
        /// </summary>
        public ConnectorOptions Options {  get { return _Options; } }
        /// <summary>
        /// Is end of file reached
        /// </summary>
        public bool EndOfData { get { return _EndOfData; } }
        /// <summary>
        /// Column name list
        /// </summary>
        public ConnectorOptionsHeader[] Columns
        {
            get
            {
                return _Options.HeaderInformation.ToArray(); 
            }
        }
        /// <summary>
        /// Get Header Index from name
        /// </summary>
        public int GetHeaderIndex(string name) 
        {
            var header = Options.GetColumnHeader(name);
            if (header != null) return header.Index;
            else
                return -1;
        }
        /// <summary>
        /// Key information
        /// </summary>
        public Key Key 
        { 
            get { return _Key; } 
            set 
            {
                if (value == null) _Key = null;
                else 
                { 
                    if (_Key == null) _Key = value.Clone(); 
                    _Key.SetFromKey(value); }
            }
        }

        /// <summary>
        /// Get or Set Previous Key
        /// </summary>
        public Key LastKey 
        { 
            get { return _PreviousKey; } 
            set
            {
                if (value == null) _PreviousKey = null;
                else
                {
                    if (_PreviousKey == null) _PreviousKey = value.Clone();
                    _PreviousKey.SetFromKey(value);
                }
            }
        }

        /// <summary>
        /// Get new row data
        /// </summary>
        /// <returns>Data</returns>
        public virtual string[] GetData()
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Get value of key of current row
        /// </summary>
        /// <returns></returns>
        public virtual string GetKeyValue()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise</param>
        public virtual void Open(bool allowSort = true)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise</param>
        public virtual async Task OpenAsync(bool allowSort = true)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Close file
        /// </summary>
        public virtual void Close()
        {
        }

        /// <summary>
        /// Read line
        /// </summary>
        /// <returns>true if line read, false if end of file</returns>
        public virtual bool ReadLine()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Read line
        /// </summary>
        /// <returns>true if line read, false if end of file</returns>
        public virtual async Task<bool> ReadLineAsync()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public virtual string[][] ReadLines(int rowCount)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Read lines async
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public virtual async Task<string[][]> ReadLinesAsync(int rowCount)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public virtual int ReadChunks(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public virtual async Task<int> ReadChunksAsync(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Fill data in data object
        /// </summary>
        /// <param name="data">Data object to fill</param>
        public virtual void FillData(IAddKeyValuePair data)
        {
            if (_Data == null) return;
            foreach (var header in Options.HeaderInformation)
            {
                data.Add(header.DisplayColumnName, _Data[header.Index]);
            }
        }

        /// <summary>
        /// Set Header
        /// </summary>
        /// <param name="header">Header information</param>
        /// <param name="rawHeader">Header Row string</param>
        public void SetHeader(string[] header, string rawHeader)
        {
            _RawHeader = rawHeader;
            bool hasHeaderDefinition = Options.Header.Length > 0;
            List<int> cols = new List<int>();
            
            var lowerHeader = header.Select(x => x.ToLower()).ToArray();
            int index = 0;
            if (hasHeaderDefinition && Options.Header.Length != header.Length) throw new ArgumentException($"Header columns doesn't fit to header defined in options");
            foreach (var headerColumn in lowerHeader)
            {
                if (hasHeaderDefinition && string.Compare(Options.HeaderInformation[index].ColumnName ,headerColumn)!=0) throw new ArgumentException($"Column Name for Column {index} doesn't match with Header definition in options");
            
                if (!hasHeaderDefinition)
                {
                    Options.AddHeader(headerColumn, typeof(string));
                }
                
                index++;
            }
     
        }
        /// <summary>
        /// Define parent FileMerger
        /// </summary>
        /// <param name="merger">Parent File Merger</param>
        public void SetFileMerger(FileMerger merger)
        {
            _Merger = merger;
        }

        /// <summary>
        /// Set Key values
        /// </summary>
        /// <param name="fileMerger"></param>
        public void SetKeyValues()
        {
            
            _Key = new Key(this);
            int index = 0;
            string colName;
            string colTypeName;
            foreach (var col in _Options.KeyColumnsName)
            {
                var colInfo = col.Split(':');
                colName = Options.Source+colInfo[0];
                if (colInfo.Length > 1)
                    colTypeName = colInfo[1];
                else
                    colTypeName = "";
                
                var header = Options.GetColumnHeader(colName);
                if (header == null)
                    throw new MissingFieldException($"Column '{colName}' defined as Key is missing");
                index = header.Index;
                if (!header.TypeHasBeenSet && colTypeName != "")
                    header.SetTypeFromName(colTypeName);
                else if (header.TypeHasBeenSet && colTypeName == "")
                    colTypeName = header.ColumnTypeName;
                else if (!header.TypeHasBeenSet && colTypeName == "")
                {
                    colTypeName = "string";
                    header.SetTypeFromName(colTypeName);
                }
                var keyItem = _Key.AddKey(index, colName,colTypeName);
                if (keyItem.ColumnType != header.ColumnType)
                    throw new ArgumentException($"Type '{colTypeName}' of Key for column '{colName}' is different of those defined ('{header.ColumnTypeName}')");
                

                
            }
            _PreviousKey = _Key.Clone(true);
            
        }



        /// <summary>
        /// Compare 2 Connector
        /// </summary>
        /// <param name="x">1st Connector</param>
        /// <param name="y">2nd Connector</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public int Compare(IMergerConnector x, IMergerConnector y)
        {
            int ret = 0;
            for(int i=0;i<_Options.KeyColumnsName.Length;i++)
            {
                ret = (x.Key.CompareTo(y.Key));
                if (ret != 0)
                    return ret;
            }
            return 0;
        }
        /// <summary>
        /// Write Data
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public virtual void Write(StreamWriter stream,string data)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Write Data async
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public virtual async Task WriteAsync(StreamWriter stream, string data)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Write header
        /// </summary>
        /// <param name="writer">Writer to use</param>
        /// <param name="displayName">If true write Source+Column Name, otherwise write only Column name</param>
        public void WriteHeader(StreamWriter writer, bool displayName = false)
        {
            if (Options.HasHeader)
            {
                Write(writer, _RawHeader);
            }
        }

        /// <summary>
        /// Write header
        /// </summary>
        /// <param name="writer">Writer to use</param>
        /// <param name="displayName">If true write Source+Column Name, otherwise write only Column name</param>
        public async Task WriteHeaderAsync(StreamWriter writer, bool displayName = false)
        {
            if (Options.HasHeader)
            {
                await WriteAsync(writer, _RawHeader);
            }
        }

        /// <summary>
        /// Get current read Row number 
        /// </summary>
        public int RowNumber {  get { return _RowNumber; } }
        /// <summary>
        /// Return Source name of the connector
        /// </summary>
        public string Source {  get { return Options.Source; } }
        /// <summary>
        /// Clone the connector
        /// </summary>
        /// <param name="filename">new filename</param>
        /// <param name="forSort">true if Clone for Sort, false otherwise</param>
        /// <returns>Cloned connector</returns>
        public virtual IMergerConnector Clone(string filename, bool forSort = false)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Sort current file and use it
        /// </summary>
        public virtual void Sort()
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Sort current file and use it
        /// </summary>
#pragma warning disable CS1998 // Cette méthode async n'a pas d'opérateur 'await' et elle s'exécutera de façon synchrone
        public virtual async Task SortAsync()
#pragma warning restore CS1998 // Cette méthode async n'a pas d'opérateur 'await' et elle s'exécutera de façon synchrone
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Define if this connector can be sorted.
        /// return true if can be sorted using Sort function, false otherwise
        /// </summary>
        public virtual bool CanSort { get { return false; } }

        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            Close();
        }
        /// <summary>
        /// Return Connector information
        /// </summary>
        /// <returns>Connector information</returns>
        public override string ToString()
        {
            return $"{this.GetType().Name} {Name}";
        }
        /// <summary>
        /// Compare obj with this object
        /// </summary>
        /// <param name="obj">Other object to compare</param>
        /// <returns>true if equals, false otherwise</returns>
        public override bool Equals(object obj)
        {
            BaseConnector bcObj=obj as BaseConnector;
            if (obj.GetType() != this.GetType() || bcObj==null) return false;
            return Name.Equals(bcObj.Name);
        }
        /// <summary>
        /// Return the hashcode for this connector
        /// </summary>
        /// <returns>32-bits signed integer hashcode</returns>
        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }
        /// <summary>
        /// Create Connector from ConnectorOption object
        /// </summary>
        /// <param name="options">ConnectorOption object</param>
        /// <returns>Created Connector</returns>
        public static BaseConnector Create(ConnectorOptions options)
        {
            if (options is CsvConnectorOptions csvConnectorOptions)
                return new CSVFileConnector(csvConnectorOptions);
            else if (options is FixedWidthConnectorOptions fixedWidthConnectorOptions)
                return new FixedWidthFileConnector(fixedWidthConnectorOptions);
            else if (options is ExcelConnectorOptions excelConnectorOptions)
                return new ExcelFileConnector(excelConnectorOptions);
            else if (options is SqlConnectorOptions sqlConnectorOptions)
                return new SqlConnector(sqlConnectorOptions);
            else
                return null;
        }
    }
}
