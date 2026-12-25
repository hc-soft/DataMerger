using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataMerger.Connectors.Options;

namespace DataMerger
{
    /// <summary>
    /// Manage associated Data (merged row information)
    /// </summary>
    public class DataManager : IAddKeyValuePair
    {
        #region Private properties
        private Dictionary<string, DataItem> _Data = new Dictionary<string, DataItem>();
        private int _CurrentIndex = 0;
        private FileMerger _Merger = null;
        #endregion
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="parent">DataMerger object</param>
        public DataManager(FileMerger parent) { _Merger = parent; }

        /// <summary>
        /// Add columns
        /// </summary>
        /// <param name="columns">Array of column names</param>
        public void AddColumns(ConnectorOptionsHeader[] columns)
        {
            int index = 0;
            foreach (var col in columns)
            {
                _Data.Add(col.DisplayColumnName, new DataItem(this, col.DisplayColumnName, index,col));
                index++;
            }
        }
        /// <summary>
        /// Get Item from his name
        /// </summary>
        /// <param name="name">Column name</param>
        /// <returns></returns>
        public DataItem GetItem(string name) { if (_Data.ContainsKey(name)) return _Data[name]; else return null; }
        /// <summary>
        /// Set a Value for current line
        /// </summary>
        /// <param name="name">Column name</param>
        /// <param name="value">Value</param>
        /// <param name="currentIndex">Current row index</param>
        public void SetValue(string name, string value, int currentIndex = -1)
        {
            if (_Data.ContainsKey(name))
            {
                _Data[name].SetValue(value, currentIndex);
            }
        }


        /// <summary>
        /// Get DataMerger object
        /// </summary>
        FileMerger Parent { get { return _Merger; } }
        public void IncrementIndex() { _CurrentIndex++; }
        /// <summary>
        /// Get index of current row
        /// </summary>
        public int CurrentIndex { get { return _CurrentIndex; } }
        /// <summary>
        /// Add a Value for current row
        /// </summary>
        /// <param name="key">Column name</param>
        /// <param name="value">Value</param>
        public void Add(string key, string value)
        {
            SetValue(key, value, _CurrentIndex);
        }
        /// <summary>
        /// Get data of current line
        /// </summary>
        /// <param name="all">if true return all values, else return only not null</param>
        /// <returns>Array of Items</returns>
        public DataItem[] GetData(bool all)
        {
            if (all)
            {
                return _Data.Values.ToArray();
            }
            else
                return _Data.Values.Where(x => x.CurrentIndex == _CurrentIndex).ToArray();
        }
        /// <summary>
        /// Return column names
        /// </summary>
        public string[] Columns { get { return _Data.Values.Select(x => x.Key).ToArray(); } }
        /// <summary>
        /// Display object information
        /// </summary>
        /// <returns>Information of this object</returns>
        public override string ToString()
        {
            return $"{_Data.Count} columns";
        }
    }
}
