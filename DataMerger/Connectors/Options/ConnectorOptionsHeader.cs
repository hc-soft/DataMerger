using System;
using System.Collections.Generic;
using DataMerger.Connectors;
using System.Text;
using System.Text.RegularExpressions;

namespace DataMerger.Connectors.Options
{
    /// <summary>
    /// Manage header information (Column)
    /// </summary>
    public class ConnectorOptionsHeader
    {
        private static Regex _HeaderDefinitionRegex = new Regex(@"(?<name>([\w.-_]+))\s*:\s*(?<type>(\w+))\s*\(\s*(?<offset>(\d+))\s*:\s*(?<length>(\d+))\s*\)|(?<name>([\w.-_]+))\s*\(\s*(?<offset>(\d+))\s*:\s*(?<length>(\d+))\s*\)|\s*(?<name>([\w.-_]+))\s*:\s*(?<type>(\w+))\s*|\s*(?<name>([\w.-_]+))\s*");
        private ConnectorOptions _Options = null;
        private bool _TypeHasBeenSet = false;
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="options">Object Options</param>
        public ConnectorOptionsHeader(ConnectorOptions options = null)
        {
            _Options = options;
            ColumnName = "";
            ColumnType = typeof(string);
            Index = -1;
            Offset = -1;
            Length = -1;
        }
        /// <summary>
        /// Constructor with Data provided
        /// </summary>
        /// <param name="options">Option object (parent)</param>
        /// <param name="columnName">Column name</param>
        /// <param name="columnType">Column Type</param>
        /// <param name="index">Column index (0-based)</param>
        /// <param name="offset">Offset (for Fixed length files), start 0</param>
        /// <param name="length">Column length (for Fixed length files)</param>
        public ConnectorOptionsHeader(ConnectorOptions options, string columnName, Type columnType, int index, int offset = -1, int length = -1)
        {
            _Options = options;
            ColumnName = columnName;
            if (ColumnType == null)
            {
                columnType = typeof(string);
            }
            else
            {
                ColumnType = columnType;
                _TypeHasBeenSet = true;
            }
            Index = index;
            Offset = offset;
            Length = length;
        }
        /// <summary>
        /// Constructor with string info to be decoded
        /// </summary>
        /// <param name="options">Option object (parent)</param>
        /// <param name="headerString">string containing header/column definition (format is : columnName[:Type][(Offset:Length)]</param>
        /// <param name="index">Column index (0-based)</param>
        public ConnectorOptionsHeader(ConnectorOptions options, string headerString, int index = -1)
        {
            _Options = options;

            Index = index;
            Offset = -1;
            Length = -1;
        }
        /// <summary>
        /// Column Name
        /// </summary>
        public string ColumnName { get; private set; }
        /// <summary>
        /// Get Display name (Source+ColumnName)
        /// </summary>
        public string DisplayColumnName { get { return $"{(Connector != null ? Connector.Source : "")}{ColumnName}"; } }

        /// <summary>
        /// Column Index
        /// </summary>
        public int Index { get; private set; }
        /// <summary>
        /// Column Offset (for Fixed Width Files)
        /// </summary>
        public int Offset { get; private set; }
        /// <summary>
        /// Column Length (for Fixed Width Files)
        /// </summary>
        public int Length { get; private set; }
        /// <summary>
        /// Column Type 
        /// </summary>
        /// <remarks>Supported types are : string, int, long, float, double</remarks>
        public Type ColumnType { get; private set; }
        /// <summary>
        /// Get Type name from Type object
        /// </summary>
        /// <param name="type">Type</param>
        /// <returns>Type name (string|int|long|double)</returns>
        public static string GetTypeName(Type type)
        {
            var name = "string";
            if (type == null) return "string";
            switch (type.Name.ToLower())
            {
                case "int":
                case "short":
                case "int16":
                case "int32":
                    name = "int";
                    break;
                case "int64":
                case "long":
                    name = "long";
                    break;
                case "float":
                case "double":
                    name = "double";
                    break;
            }
            return name;
        }
        /// <summary>
        /// Get Type name for the column
        /// </summary>
        public string ColumnTypeName
        {
            get
            {

                return GetTypeName(ColumnType);

            }
        }
        /// <summary>
        /// Set Column type from Type name
        /// </summary>
        /// <param name="typeName">Name of the type</param>
        public void SetTypeFromName(string typeName)
        {
            switch (typeName.ToLower())
            {
                case "int":
                    ColumnType = typeof(int);
                    break;
                case "long":
                    ColumnType = typeof(long);
                    break;
                case "float":
                case "double":
                    ColumnType = typeof(double);
                    break;
                case "":
                case "string":
                case "str":
                    ColumnType = typeof(string);
                    break;
                default:
                    throw new ArgumentException($"Type '{typeName} is not supported (supported types : string, int, long)'");
            }
            _TypeHasBeenSet = typeName != "";
        }
        /// <summary>
        /// Get associated connector
        /// </summary>
        public IMergerConnector Connector { get { return _Options != null ? _Options.Connector : null; } }
        /// <summary>
        /// Get parent Connector Options object
        /// </summary>
        public ConnectorOptions Options { get { return _Options; } }
        /// <summary>
        /// Decode header string definition
        /// </summary>
        /// <param name="headerDefinition">string containing header/column definition (format is : columnName[:Type][(Offset:Length)]</param>
        /// <param name="columnIndex">Column index (0-based)</param>
        /// <returns></returns>
        public ConnectorOptionsHeader DecodeHeaderDefinition(string headerDefinition, int columnIndex)
        {
            var m = _HeaderDefinitionRegex.Match(headerDefinition);
            if (m.Success)
            {
                ColumnName = m.Groups["name"].Value;
                if (ColumnName == "") throw new ArgumentException($"Column name is missing");
                SetTypeFromName(m.Groups["type"].Value);
                if (m.Groups["offset"].Value != "")
                {
                    if (m.Groups["length"].Value == "") throw new ArgumentException($"Bad offset/length definition");
                    Offset = int.Parse(m.Groups["offset"].Value);
                    Length = int.Parse(m.Groups["length"].Value);
                }
                else
                {
                    Offset = -1;
                    Length = -1;
                }
                Index = columnIndex;
            }
            else
                throw new ArgumentException($"Header '{headerDefinition}' doesn't have the good format (name[:type][(offset:length)]");
            return this;
        }

        /// <summary>
        /// Create Header object from definition
        /// </summary>
        /// <param name="headerDefinition">Header Definition</param>
        /// <param name="columnIndex">Column index</param>
        /// <returns>Header object</returns>
        public static ConnectorOptionsHeader Create(ConnectorOptions options, string headerDefinition, int columnIndex)
        {
            var header = new ConnectorOptionsHeader(options);
            header.DecodeHeaderDefinition(headerDefinition, columnIndex);
            return header;
        }
        /// <summary>
        /// Create Header object 
        /// </summary>
        /// <param name="options">Parent ConnectorOptions object</param>
        /// <param name="columnName">Column name</param>
        /// <param name="columnType">Column Type</param>
        /// <param name="columnIndex">Column index</param>
        /// <param name="offset">Column offset (for Fixed Length files)</param>
        /// <param name="length">Column length (for fixed Length files)</param>
        /// <returns>Header object</returns>
        public static ConnectorOptionsHeader Create(ConnectorOptions options, string columnName, Type columnType, int columnIndex, int offset = -1, int length = -1)
        {
            var header = new ConnectorOptionsHeader(options, columnName, columnType, columnIndex, offset, length);

            return header;
        }
        /// <summary>
        /// Set value content according to the column type
        /// </summary>
        /// <param name="value">Value to set</param>
        /// <param name="destinationValue">Destination variable</param>
        /// <returns>Destination variable</returns>
        public object SetValue(string value, object destinationValue)
        {
            switch (ColumnType.Name.ToLower())
            {
                case "Int32":
                    destinationValue = Convert.ToInt32(value);
                    break;
                case "Int64":
                    destinationValue = Convert.ToInt64(value);
                    break;
                default:
                    destinationValue = value;
                    break;
            }
            return destinationValue;
        }
        /// <summary>
        /// Display column definition
        /// </summary>
        /// <returns>Column definition</returns>
        public override string ToString()
        {
            var str = $"{ColumnName}:{ColumnTypeName}";
            if (Offset >= 0)
            {
                str += $"[{Offset}:{Length}]";
            }
            return str;
        }
        /// <summary>
        /// Set column index
        /// </summary>
        /// <param name="index">Index of the column (0-based)</param>
        public void SetColumnIndex(int index)
        {
            Index = index;
        }
        /// <summary>
        /// Set parent option
        /// </summary>
        /// <param name="options">Parent options</param>
        public void SetOptions(ConnectorOptions options)
        {
            _Options = options;
        }
        /// <summary>
        /// true if Type has been explicitely defined , false otherwise
        /// </summary>
        public bool TypeHasBeenSet { get { return _TypeHasBeenSet && ColumnType != null; } }


    }
}
