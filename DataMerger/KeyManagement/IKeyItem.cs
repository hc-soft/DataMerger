using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMerger.KeyManagement
{
    /// <summary>
    /// Key Item interface
    /// </summary>
    public interface IKeyItem: IComparable<IKeyItem>, IComparer<object>
    {
        /// <summary>
        /// Column type
        /// </summary>
        Type ColumnType { get; }
        /// <summary>
        /// Column type name
        /// </summary>
        string ColumnTypeName { get; }
        /// <summary>
        /// Value
        /// </summary>
        object Value { get; set; }
        /// <summary>
        /// Column index
        /// </summary>
        int ColumnIndex { get; }
        /// <summary>
        /// Column name
        /// </summary>
        string ColumnName { get; }
        /// <summary>
        /// Data of the item
        /// </summary>
        DataItem DataItem { get; }
        /// <summary>
        /// Clone current item
        /// </summary>
        /// <param name="index">new index</param>
        /// <param name="name">new name</param>
        /// <returns>Cloned KeyItem</returns>
        IKeyItem Clone(int index, string name);

    }
}
