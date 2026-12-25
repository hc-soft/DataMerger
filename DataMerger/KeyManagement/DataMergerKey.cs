using DataMerger.Connectors;
using System;
using System.Collections.Generic;
using System.Linq;


namespace DataMerger.KeyManagement
{
    /// <summary>
    /// Manage a set of Keys
    /// </summary>
    public class Key : IComparable<Key>, IComparer<string[]>
    {
        /// <summary>
        /// Associated connector
        /// </summary>
        protected BaseConnector _Connector;
        /// <summary>
        /// Key Columns
        /// </summary>
        protected List<IKeyItem> _Columns = new List<IKeyItem>();
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="connector">Connector</param>
        public Key(BaseConnector connector)
        {
           
            _Connector = connector;
        }
        /// <summary>
        /// Get Key column count
        /// </summary>
        public int ColumnCount { get { return _Columns.Count; } }
        /// <summary>
        /// Get column information from his index (0-based)
        /// </summary>
        /// <param name="index">Column index (0-based)</param>
        /// <returns>Column information</returns>
        public IKeyItem GetColumn(int index)
        {
            return _Columns[index];
        }
        /// <summary>
        /// Add a Key column
        /// </summary>
        /// <param name="index">Index of the column</param>
        /// <param name="name">Column name</param>
        /// <param name="typeName">Type name (int, long, string)</param>
        public KeyItem AddKey(int index, string name, string typeName)
        {
            Type type = typeof(string);
            switch (typeName)
            {
                case "long":
                case "int":
                    type = typeof(long);
                    break;
            }
            return AddKey(index, name, type);
        }
        /// <summary>
        /// Add a Key column
        /// </summary>
        /// <param name="index">Index of the column</param>
        /// <param name="name">Column name</param>
        /// <param name="type">Type of the column</param>
        public KeyItem AddKey(int index, string name, Type type)
        {
            KeyItem newKey;
            switch (type.Name.ToLower())
            {
                case "int":
                case "long":
                case "int16":
                case "int32":
                case "int64":
                    newKey = new LongKeyItem(index, name);
                    
                    break;
                case "string":
                    newKey=new StringKeyItem(index, name);
                    break;
                default:
                    throw new NotSupportedException($"Unsupported Key of type {type.Name}");
            }
            _Columns.Add(newKey);
            return newKey;

        }
        /// <summary>
        /// Compare this KeyItem with another
        /// </summary>
        /// <param name="other">Other KeyItem to compare with</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public int CompareTo(Key other)
        {
            int result = 0;
            for (int i = 0; i < _Columns.Count; i++)
            {
                if (_Columns[i].GetType() != other._Columns[i].GetType())
                    throw new FormatException($"Type '{_Columns[i].ColumnTypeName}' for Key '{_Columns[i].ColumnName}' from connector '{this._Connector.Name}' is different of type '{other._Columns[i].ColumnTypeName}' for Key '{other._Columns[i].ColumnName}' from connector '{other._Connector.Name}'");
                result = _Columns[i].CompareTo(other.GetColumn(i));
                if (result != 0) return result;
            }
            return 0;
        }
        /// <summary>
        /// Get list of Key columns
        /// </summary>
        public IKeyItem[] Columns { get { return _Columns.ToArray(); } }

        /// <summary>
        /// Get or Set Key columns names
        /// </summary>
        public string[] ColumnsName
        {
            get { return _Columns.Select(x =>  x.ColumnName.ToLower()).ToArray(); }
            set
            {

                int index = 0;
                string colName;
                string colTypeName;
                foreach (var col in value)
                {
                    var colInfo = col.Split(':');
                    colName = colInfo[0];
                    if (colInfo.Length > 1)
                        colTypeName = colInfo[1];
                    else
                        colTypeName = "";
                    var header = _Connector.Options.GetColumnHeader(colName);
                    if (header != null)
                    {
                        index = header.Index;
                        
                    }
                    else
                        throw new MissingFieldException($"Column Key '{colName}' doesn't exists");
                    if (colTypeName == "" && header.TypeHasBeenSet)
                        colTypeName = header.ColumnType.Name;
                    if (colTypeName == "") colTypeName = "string";
                    var keyItem = AddKey(index, colName, colTypeName);

                    // Force Type with type of Key, if Type has not been defined in header
                    if (!header.TypeHasBeenSet)
                        header.SetTypeFromName(colTypeName);
                    else
                    {
                        // Else check type defined in header with type define in Key
                        if (header.ColumnType != keyItem.ColumnType)
                            throw new ArgumentException($"Type mismatch for column '{colName}' Type of the Key is '{keyItem.ColumnType.Name}' and type defined in header is '{header.ColumnType.Name}'");
                    }

                }
            }
        }


        /// <summary>
        /// Set Valuesof Keys for current row
        /// </summary>
        /// <param name="data">Data of current row</param>
        public void SetValues(string[] data)
        {
            for (int i = 0; i < _Columns.Count; i++)
            {
                _Columns[i].Value = data[_Columns[i].ColumnIndex];
            }
        }
        /// <summary>
        /// Display object information
        /// </summary>
        /// <returns>object information</returns>
        public override string ToString()
        {
            return string.Join(",", _Columns.Select(x => $"{x.ColumnName}={x.Value.ToString()}"));
        }
        /// <summary>
        /// Check if 2 key are compliant (same type)
        /// </summary>
        /// <param name="other">Other Key to compare</param>
        /// <returns>true if compliant , false otherwise</returns>
        public bool CheckKeyCompliance(Key other)
        {
            for (int keyItemIndex = 0; keyItemIndex < _Columns.Count; keyItemIndex++)
            {
                if (_Columns[keyItemIndex].ColumnType != other.GetColumn(keyItemIndex).ColumnType)
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// Clone Key 
        /// </summary>
        /// <returns>New Key</returns>
        public Key Clone(bool keepName = false)
        {
            var clone = new Key(this._Connector);
            for(int i=0;i<_Columns.Count;i++)
            {
                if (keepName)
                    clone.AddKey(i, _Columns[i].ColumnName, _Columns[i].ColumnType);
                else
                    clone.AddKey(i, $"key{i}", _Columns[i].ColumnType);
            }
            return clone;
        }
        /// <summary>
        /// Set value from other key
        /// </summary>
        /// <param name="key">other key</param>
        public void SetFromKey(Key key)
        {
            if (key != null)
            {
                for (int i = 0; i < key.ColumnCount; i++)
                {
                    GetColumn(i).Value = key.GetColumn(i).Value;
                }
            }
            else
            {
                for (int i = 0; i < ColumnCount; i++)
                {
                    GetColumn(i).Value = null;
                }
            }

        }
        /// <summary>
        /// Compare 2 KeyItems
        /// </summary>
        /// <param name="x">1st KeyItem</param>
        /// <param name="y">2nd KeyItem</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public int Compare(string[] x, string[] y)
        {
            int result = 0;
            for (int i = 0; i < _Columns.Count; i++)
            {
                result = _Columns[i].Compare(x[_Columns[i].ColumnIndex], y[_Columns[i].ColumnIndex]);
                
                if (result != 0) return result;
            }
            return 0;
        }
        /// <summary>
        /// Return true if Key is null, false otherwise
        /// </summary>
        public bool IsNull
        {
            get {
                return !_Columns.Any(x => x.Value != null);
            }
        }
        /// <summary>
        /// Return array with Key values
        /// </summary>
        public string[] Values
        {
            get
            {
                return _Columns.Select(x => x.Value.ToString()).ToArray();
            }
        }
    }
    

 
}
