using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMerger.KeyManagement
{
    /// <summary>
    /// Key Item
    /// </summary>
    public class KeyItem : IKeyItem
    {

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="columnIndex">Index of the column</param>
        /// <param name="columnName">Name of the column</param>
        public KeyItem(int columnIndex, string columnName)
        {

            ColumnIndex = columnIndex;
            ColumnName = columnName;
        }
        /// <summary>
        /// Column type
        /// </summary>
        public virtual Type ColumnType { get { throw new NotImplementedException("You can use KeyItem, use derived class"); } }
        /// <summary>
        /// Get or Set Current Value
        /// </summary>
        public virtual object Value
        {
            get { return null; }
            set { }
        }


        /// <summary>
        /// Get current DataItem for this Key
        /// </summary>
        public DataItem DataItem { get; private set; }
        /// <summary>
        /// Get Column index
        /// </summary>
        public int ColumnIndex { get; private set; }
        /// <summary>
        /// Get Column name
        /// </summary>
        public string ColumnName { get; private set; }
        /// <summary>
        /// Clone this Key Item
        /// </summary>
        /// <param name="index">New column index</param>
        /// <param name="name">New column name</param>
        /// <returns>Cloned KeyItem</returns>
        public virtual IKeyItem Clone(int index, string name)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Compare 2 KeyItems
        /// </summary>
        /// <param name="x">1st KeyItem</param>
        /// <param name="y">2nd KeyItem</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public virtual int Compare(object x, object y)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Compare this KeyItem with another
        /// </summary>
        /// <param name="other">Other KeyItem to compare with</param>
        /// <returns>=0 if equal, <0 if 1st less than 2nd and >0 if 1st greater than second</returns>
        public virtual int CompareTo(IKeyItem other)
        {
            throw new NotImplementedException("You can use KeyItem, use derived class");
        }
        /// <summary>
        /// Name of column Type
        /// </summary>
        public virtual string  ColumnTypeName { get { return "none";} }
      
    }
}
