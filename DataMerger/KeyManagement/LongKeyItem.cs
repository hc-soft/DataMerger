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
    public class LongKeyItem : KeyItem
    {
        private long? _Value = null;
        private long _Default = -1;

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="columnIndex">Index of the column</param>
        /// <param name="columnName">Name of the column</param>
        public LongKeyItem(int columnIndex,string columnName) : base(columnIndex,columnName)  {  }
        /// <summary>
        /// Column type
        /// </summary>
        public override Type ColumnType { get { return typeof(long); } }

        /// <summary>
        /// Get or Set Current Value
        /// </summary>
        public override object Value
        {
            get { return _Value; }
            set {
                if (value == null) _Value = null;
                else if (value is long)
                    _Value = (long)value;
                else if (value is int)
                    _Value = (int)value;
                else
                    _Value = long.Parse(value.ToString());
            }
        }
        /// <summary>
        /// Return Typed value (Int64)
        /// </summary>
        public long TypedValue { get { if (_Value.HasValue) return _Value.Value; else return _Default; } set { _Value = value; } }

        /// <summary>
        /// Compare this KeyItem with another
        /// </summary>
        /// <param name="other">Other KeyItem to compare with</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public override int CompareTo(IKeyItem other)
        {
            if (!(other is LongKeyItem)) throw new ArgumentException($"Other Key is not a Long Key");
            return _Value.Value.CompareTo(((LongKeyItem)other).TypedValue);
        }
        /// <summary>
        /// Clone this Key Item
        /// </summary>
        /// <param name="index">New column index</param>
        /// <param name="name">New column name</param>
        /// <returns>Cloned KeyItem</returns>
        public override IKeyItem Clone(int index, string name)
        {
            return  new LongKeyItem( index, name);
        }
        /// <summary>
        /// Compare 2 KeyItems
        /// </summary>
        /// <param name="x">1st KeyItem</param>
        /// <param name="y">2nd KeyItem</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public override int Compare(object x, object y)
        {
            if (x is long)
                return ((long)x).CompareTo((long)y);
            else
                return (long.Parse(x.ToString()).CompareTo(long.Parse(y.ToString())));
        }
        public override string ColumnTypeName { get { return "long"; } }
    }
}
