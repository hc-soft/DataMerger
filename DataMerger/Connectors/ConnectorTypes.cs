using System;
using System.Collections.Generic;
using System.Text;

namespace DataMerger.Connectors
{
    public enum ConnectorTypes
    {
        /// <summary>
        /// No Type defined
        /// </summary>
        None,
        /// <summary>
        /// Csv Connector
        /// </summary>
        Csv,
        /// <summary>
        /// Fixed Column Text file
        /// </summary>
        Fixed,
        /// <summary>
        /// MSSQL Query
        /// </summary>
        Sql,
        /// <summary>
        /// Excel file
        /// </summary>
        Excel
    }
}
