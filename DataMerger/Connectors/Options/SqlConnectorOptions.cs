using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using DataMerger.Connectors;
using System.Text;

namespace DataMerger.Connectors.Options
{
    public class SqlConnectorOptions : ConnectorOptions
    {
        public enum DatabaseTypes
        {
            /// <summary>
            /// Use external Command object
            /// </summary>
            None,
            /// <summary>
            /// SQL Server Database
            /// </summary>
            MSSQL,
            /// <summary>
            /// MySQL Database
            /// </summary>
            MySQL
        }
        #region Private properties
        private string _ConnectionString  = "";
        private string _CommandText  = "";
        private int _Timeout  = -1;
        private DatabaseTypes _DatabaseType = DatabaseTypes.None;
        #endregion

        /// <summary>
        /// Initialize SqlConnectorOption object
        /// </summary>
        public SqlConnectorOptions() : base() { }
        /// <summary>
        /// Get Connector Type
        /// </summary>
        public override ConnectorTypes Type => ConnectorTypes.Sql;

        /// <summary>
        /// Get or Set command to use
        /// </summary>
        public IDbCommand Command { get; set; } = null;
        /// <summary>
        /// Get or Set ConnectionString
        /// </summary>
        public string ConnectionString 
        {
            get
            {
                if (!string.IsNullOrEmpty(_ConnectionString)) return _ConnectionString;
                else return Command?.Connection.ConnectionString;
            }
            set 
            {
                _ConnectionString = value;
            }
        }
        /// <summary>
        /// Get or Set CommandText
        /// </summary>
        public string CommandText
        {
            get
            { 
                if(!string.IsNullOrEmpty(_CommandText)) return _CommandText;
                else return Command?.CommandText;
            }
            set 
            { 
                _CommandText= value;
            }
        }
        /// <summary>
        /// Get or Set Timeout in second
        /// </summary>
        public int Timeout
        {
            get 
            {
                if (_Timeout >= 0) return _Timeout;
                else return Command?.CommandTimeout??-1;
            }
            set 
            { 
                _Timeout = value;
                if (Command!=null) { Command.CommandTimeout = value; }
            }
        }
        /// <summary>
        /// Get or Set Database Type (None if Command provided)
        /// </summary>
        public DatabaseTypes DatabaseType
        {
            get
            {
                return _DatabaseType;
            }
            set 
            { 
                if (value== DatabaseTypes.None && !string.IsNullOrEmpty(_ConnectionString)) { throw new ArgumentException($"Database Type must not be None when provide ConnectionString/CommandText"); }
                _DatabaseType = value;
            }
        }

        /// <summary>
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected override void Copy(ConnectorOptions options, bool forSort = false)
        {
            base.Copy(options,forSort);

            if (options is SqlConnectorOptions sqlOptions)
            {
               Command = sqlOptions.Command;
            }
        }
        /// <summary>
        /// Validate Options
        /// </summary>
        /// <param name="connector"></param>
        /// <exception cref="ArgumentException">Bad argument in Options</exception>
        public override void Validate(IMergerConnector connector, bool forSort = false)
        {
            base.Validate(connector,forSort);

            if (Command == null && (string.IsNullOrEmpty(_CommandText) || string.IsNullOrEmpty(_ConnectionString) || _DatabaseType== DatabaseTypes.None))
                throw new ArgumentException($"Provide a Command object or ConnectionString/CommandText and DatabaseType (!= None)");

            if (Source == "" && !forSort)
            {
                throw new ArgumentException($"Source must be provided");
            }
        }
        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public override ConnectorOptions Clone(IMergerConnector connector, bool forSort=false)
        {
            SqlConnectorOptions o = new SqlConnectorOptions();
            o.SetConnector(connector,forSort);
            o.Copy(this,forSort);
            o.Validate(connector, forSort);

            return o;
        }
    }
}
