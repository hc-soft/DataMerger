using DataMerger.Connectors;
using DataMerger.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace DataMerger.Connectors.Options
{
    /// <summary>
    /// Manage connector options
    /// </summary>
    public class ConnectorOptions
    {
        private Dictionary<string, ConnectorOptionsHeader> _Header;
        private ConnectorOptionsHeader[] _Index;
        private string[] _HeaderInput;
        private IMergerConnector _Connector = null;
        protected string _Name = "";

        /// <summary>
        /// Default constructor
        /// </summary>
        public ConnectorOptions()
        {

            HasHeader = true;
            KeyColumnsIndex = new int[1] { 0 };
            KeyColumnsName = null;
            Skip = 0;
            Source = "";
            KeyType = typeof(string);
            InitHeader();
            Default = null;
        }
        /// <summary>
        /// Init Header
        /// </summary>
        private void InitHeader()
        {
            _Header = new Dictionary<string, ConnectorOptionsHeader>(StringComparer.InvariantCultureIgnoreCase);
            _Index = null;
        }
        /// <summary>
        /// Get Name of connection
        /// </summary>
        /// <returns></returns>
        public virtual void SetName()
        {
            if (string.IsNullOrEmpty(_Name))
            {
                if (!string.IsNullOrEmpty(Source)) _Name = Source;
            }
        }

        /// <summary>
        /// Get or Set Logical Name of Connection
        /// </summary>
        public string Name { get { return _Name; } set { _Name = value; } }

        /// <summary>
        /// Type of Connector
        /// </summary>
        public virtual ConnectorTypes Type { get { return ConnectorTypes.None; } }


        /// <summary>
        /// Get or Set Type of Key
        /// </summary>
        public Type KeyType { get; set; }
        /// <summary>
        /// Get or Set Source name
        /// </summary>
        public string Source { get; set; }
        /// <summary>
        /// Has header
        /// </summary>
        public bool HasHeader { get; set; }

        /// <summary>
        /// Get or Set  List of index of key columns
        /// </summary>
        public int[] KeyColumnsIndex { get; set; }
        /// <summary>
        /// Get or Set Number of rows to skip
        /// </summary>
        public int Skip { get; set; }
        /// <summary>
        /// Get or Set  Names of Key column
        /// </summary>
        public string[] KeyColumnsName { get; set; }

        


        /// <summary>
        /// Associated Connector
        /// </summary>
        public IMergerConnector Connector { get { return _Connector; } }

        public void SetConnector(IMergerConnector connector, bool forSort=false)
        {
            _Connector = connector;
            //Validate(connector, forSort);
        }

        /// <summary>
        /// Get or Set Header definition (if HasHeader=false) 
        /// </summary>
        public string[] Header
        {
            get { return _Header.Select(x => x.ToString()).ToArray(); }
            set
            {
                _HeaderInput = value;
                InitHeader();
                foreach (var h in value)
                {
                    AddHeader(h);
                }
                _Index = _Header.Values.OrderBy(x => x.Index).ToArray();
            }
        }
        /// <summary>
        /// Get Column names
        /// </summary>
        public string[] ColumnNames(bool displayName = false)
        {
            if (displayName)
                return _Header.Values.OrderBy(x => x.Index).Select(x => x.DisplayColumnName).ToArray();
            else
                return _Header.Values.OrderBy(x => x.Index).Select(x => x.ColumnName).ToArray();
        }

        /// <summary>
        /// Get or Set Header information (if HasHeader=false)
        /// </summary>
        public ConnectorOptionsHeader[] HeaderInformation
        {
            get { return _Header.Values.OrderBy(x => x.Index).ToArray(); }
            set
            {

                InitHeader();
                foreach (var h in value)
                {
                    AddHeader(h);

                }
                _Index = _Header.Values.OrderBy(x => x.Index).ToArray();
            }
        }
        /// <summary>
        /// Add an header
        /// </summary>
        /// <param name="header">header object to Add</param>
        public ConnectorOptionsHeader AddHeader(ConnectorOptionsHeader header)
        {
            header.SetOptions(this);
            header.SetColumnIndex(_Header.Count);
            _Header.Add(header.ColumnName, header);
            return header;
        }
        /// <summary>
        /// Add header from string definition (Format : name[:type][(offset:length)]
        /// </summary>
        /// <param name="headerDefinition">Header string definition</param>
        public ConnectorOptionsHeader AddHeader(string headerDefinition)
        {
            var header = ConnectorOptionsHeader.Create(this, headerDefinition, _Header.Count);
            _Header.Add(header.ColumnName, header);
            return header;
        }
        /// <summary>
        /// Add header from string definition (Format : name[:type][(offset:length)]
        /// </summary>
        /// <param name="headerDefinition">Header string definition</param>
        public ConnectorOptionsHeader AddHeader(string columnName, Type columnType, int offset = -1, int length = -1)
        {
            var header = ConnectorOptionsHeader.Create(this, columnName, columnType, _Header.Count, offset, length);
            _Header.Add(header.ColumnName, header);
            return header;
        }
        /// <summary>
        /// Get or Set Columns with default Values
        /// </summary>
        public string[] Default { get; set; }

        /// <summary>
        /// Validate Options and define associated connector
        /// </summary>
        /// <param name="connector">Connector</param>
        public virtual void Validate(IMergerConnector connector, bool forSort = false)
        {

            _Connector = connector;
            foreach (var h in _Header.Values)
            {
                h.SetOptions(this);
            }
        }

        /// <summary>
        /// Get Header column from his name (with or without source)
        /// </summary>
        /// <param name="name">Column name</param>
        /// <returns>ConnectorOptionHeader or null if not exists</returns>
        public ConnectorOptionsHeader GetColumnHeader(string name)
        {
            if (name.ToLower().StartsWith(Source.ToLower())) name = name.Substring(Source.Length);
            if (_Header.ContainsKey(name))
                return _Header[name];
            else
                return null;

        }
        /// <summary>
        /// Get Header column from his index (if <0, start from last column)
        /// </summary>
        /// <param name="columnIndex">Index of the column (0-base)</param>
        /// <returns>ConnectorOptionHeader if column exists</returns>
        /// <exception cref="IndexOutOfRangeException">If index is out of range</exception>
        public ConnectorOptionsHeader GetColumnHeader(int columnIndex)
        {
            if (_Index == null || _Index.Length != _Header.Count)
                _Index = _Header.Values.OrderBy(x => x.Index).ToArray();

            if (columnIndex < 0) columnIndex = _Index.Length + columnIndex;

            if (columnIndex < 0 || columnIndex >= _Index.Length)
                throw new IndexOutOfRangeException($"Column Index {columnIndex} is out of range ({_Index.Length} columns available");
            return _Index[columnIndex];
        }
        /// <summary>
        /// Get Column Count
        /// </summary>
        public int ColumnCount { get { return _Header.Count; } }
        /// <summary>
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected virtual void Copy(ConnectorOptions options, bool forSort=false)
        {
            SetConnector (options.Connector,forSort) ;
            HasHeader = options.HasHeader;
            if (options._HeaderInput != null)
                Header = options._HeaderInput;
            else
                HeaderInformation = options.HeaderInformation;
            KeyColumnsIndex = options.KeyColumnsIndex;
            KeyColumnsName = options.KeyColumnsName;
            KeyType = options.KeyType;
            Skip = options.Skip;
            Source = options.Source;
        }

        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public virtual ConnectorOptions Clone(IMergerConnector connector,bool forSort=false)
        {
            ConnectorOptions o = new ConnectorOptions();
            o.Copy(this,forSort);
            o.Validate(connector, forSort);

            return o;
        }
        /// <summary>
        /// Create Connector Option for Type
        /// </summary>
        /// <param name="type">Type of connector</param>
        /// <returns>Connector Options</returns>
        public static ConnectorOptions Create(ConnectorTypes type)
        {
            switch (type)
            {
                case ConnectorTypes.Csv: return new CsvConnectorOptions();
                case ConnectorTypes.Fixed: return new FixedWidthConnectorOptions();
                case ConnectorTypes.Excel: return new ExcelConnectorOptions();
                case ConnectorTypes.Sql: return new SqlConnectorOptions();
                default: return null;
            }
        }


        public static ConnectorOptions[] ListFromJson(string json)
        {
            ConnectorOptions[] options = Newtonsoft.Json.JsonConvert.DeserializeObject<ConnectorOptions[]>(json,new JsonSerializerSettings {Converters=new List<JsonConverter>() { new ConnectorOptionJsonConverter() } });
            return options;
        }

        public static ConnectorOptions OptionFromJson(string json)
        {
            ConnectorOptions options = Newtonsoft.Json.JsonConvert.DeserializeObject<ConnectorOptions>(json, new JsonSerializerSettings { Converters = new List<JsonConverter>() { new ConnectorOptionJsonConverter() } });
            return options;
        }

    }


    public class ConnectorOptionJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return !objectType.IsArray && objectType == typeof( ConnectorOptions) ;
        }

        public override object ReadJson(JsonReader reader,
            Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject jo = JObject.Load(reader);

            // Using a nullable bool here in case "is_album" is not present on an item
            string stype = (string)jo.GetValue("type", StringComparison.OrdinalIgnoreCase);
            if (stype == null) throw new BadTypeException($"No Type provided");
            
            ConnectorTypes type = ConnectorTypes.None;
            if (Enum.TryParse(stype, true, out type))
            {
                ConnectorOptions options = ConnectorOptions.Create(type);
                serializer.Populate(jo.CreateReader(), options);

                return options;
            }
            else
                throw new Errors.BadTypeException($"Connector Type {stype} not supported");
        }

        public override bool CanWrite
        {
            get { return false; }
        }

        public override void WriteJson(JsonWriter writer,
            object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
