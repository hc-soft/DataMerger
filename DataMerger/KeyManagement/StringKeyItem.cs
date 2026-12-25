using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMerger.KeyManagement
{
    /// <summary>
    /// Manage a Long KeyItem
    /// </summary>
    public class StringKeyItem : KeyItem
    {
        private string _Value = null;
        private string _Default = "";

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="columnIndex">Index of the column</param>
        /// <param name="columnName">Name of the column</param>
        public StringKeyItem(int columnIndex,string columnName) : base(columnIndex,columnName)  {  }
        /// <summary>
        /// Column type
        /// </summary>
        public override Type ColumnType { get { return typeof(string); } }

        /// <summary>
        /// Get or Set Current Value
        /// </summary>
        public override object Value
        {
            get { return _Value; }
            set {
                if (value == null) _Value = null;
                else if (value is string)
                    _Value = (string)value;
                else
                    _Value = value.ToString();
                
            }
        }
        /// <summary>
        /// Return Typed value (String)
        /// </summary>
        public string TypedValue { get { if (_Value!=null) return _Value; else return _Default; } set { _Value = value; } }

        /// <summary>
        /// Compare this KeyItem with another
        /// </summary>
        /// <param name="other">Other KeyItem to compare with</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public override int CompareTo(IKeyItem other)
        {
            return _Value.CompareTo(((StringKeyItem)other).TypedValue);
        }
        /// <summary>
        /// Clone this Key Item
        /// </summary>
        /// <param name="index">New column index</param>
        /// <param name="name">New column name</param>
        /// <returns>Cloned KeyItem</returns>
        public override IKeyItem Clone(int index, string name)
        {
            return  new StringKeyItem( index, name);
        }
        /// <summary>
        /// Compare 2 KeyItems
        /// </summary>
        /// <param name="x">1st KeyItem</param>
        /// <param name="y">2nd KeyItem</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public override int Compare(object x, object y)
        {
            if (x is string)
                return ((string)x).CompareTo((string)y);
            else
                return (x.ToString().CompareTo(y.ToString()));
        }
        public override string ColumnTypeName { get { return "string"; } }
    }
}
