using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMerger
{
    /// <summary>
    /// Manage one value
    /// </summary>
    public class DataItem
    {
        #region private properties
        private string _Value = "";
        private long _LongValueCache = -1;
        private double _DoubleValueCache = 0;
        private bool _Converted = false;
        private int _Index;
        private bool _IsKey = false;
        private Connectors.Options.ConnectorOptionsHeader _Header;
        #endregion
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="parent">DataManager object (parent)</param>
        /// <param name="key">Key of the Item</param>
        /// <param name="index">Index of item</param>
        public DataItem(DataManager parent, string key, int index, Connectors.Options.ConnectorOptionsHeader header) { Key = key; _Value = ""; CurrentIndex = -1; Parent = parent; _Index = index; _Header= header;}
        /// <summary>
        /// Get Item Key (Source and Column name
        /// </summary>
        public string Key { get; private set; }
        /// <summary>
        /// Is this Itembelong to the Key
        /// </summary>
        public bool IsKey { get { return _IsKey; } set { _IsKey = value; } }
        /// <summary>
        /// Get current Value
        /// </summary>
        public string Value
        {
            get
            {
                if (CurrentIndex == Parent.CurrentIndex || CurrentIndex < 0)
                {
                    return _Value;
                }
                else
                {
                    return "";
                }
            }
        }
        /// <summary>
        /// Get current Row Index
        /// </summary>
        public int CurrentIndex { get; private set; }
        /// <summary>
        /// Display object information
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{Key}:{Value}";
        }
        /// <summary>
        /// Set current value
        /// </summary>
        /// <param name="value">Value to set</param>
        /// <param name="index">Current Row index</param>
        public void SetValue(string value, int index) { _Value = value; if (index >= 0) CurrentIndex = index; _Converted = false; }
        /// <summary>
        /// Get DataManager object
        /// </summary>
        public DataManager Parent { get; private set; }
        /// <summary>
        /// true if value is not set for current line, false otherwise
        /// </summary>
        public bool IsNull { get { return CurrentIndex != Parent.CurrentIndex && CurrentIndex >= 0; } }
        /// <summary>
        /// Get Value as Long
        /// </summary>
        /// <param name="defaultValue">Default value if value not set for current row</param>
        /// <returns>Long value or Default</returns>
        public long GetLong(long defaultValue)
        {
            if (IsNull) return defaultValue;
            else
            {

                if (!_Converted)
                {
                    _LongValueCache = Convert.ToInt64(_Value);
                    _Converted = true;
                }
                return _LongValueCache;
            }
        }
        /// <summary>
        /// Get Value as Double
        /// </summary>
        /// <param name="defaultValue">Default value if value not set for current row</param>
        /// <returns>Double value or Default</returns>
        public double GetDouble(double defaultValue)
        {
            if (IsNull) return defaultValue;
            else
            {
                if (!_Converted)
                    _DoubleValueCache = Convert.ToDouble(_Value);
                return _LongValueCache;
            }
        }
        /// <summary>
        /// Get Value as String
        /// </summary>
        /// <param name="defaultValue">Default value if value not set for current row</param>
        /// <returns>String value or Default</returns>
        public string GetString(string defaultValue)
        {
            return Value;
        }

        /// <summary>
        /// Get Value as String
        /// </summary>
        /// <param name="defaultValue">Default value if value not set for current row</param>
        /// <returns>String value or Default</returns>
        public string GetFormattedString(string defaultValue="")
        {
            if(IsNull) return defaultValue;
            switch(_Header.ColumnTypeName)
            {
                case "int":
                case "long":
                
                    
                    if (!_Converted)
                    {
                        _LongValueCache = Convert.ToInt64(_Value);
                        _Converted = true;
                    }
                    return _LongValueCache.ToString();
                    
                default:
                    return Value;
                    
            }
        }

        public Type DataType { get { return _Header.ColumnType; } }
    }
}
