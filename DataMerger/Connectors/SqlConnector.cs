using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Data;
using DataMerger.Connectors.Options;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace DataMerger.Connectors
{
    /// <summary>
    /// CSV File connector
    /// </summary>
    public class SqlConnector: BaseConnector, IDisposable
    {
        #region Private properties
        private IDataReader _Reader = null;
        private string _Row = "";
        private List<string[]> _Buffer = new List<string[]>();
        private IDbConnection _Connection = null;
        private IDbCommand _Command = null;
        #endregion
        /// <summary>
        /// Connector constructor
        /// </summary>
        /// <param name="options">Options</param>
        public SqlConnector(SqlConnectorOptions options = null) : base( options)
        {
        }

        

        /// <summary>
        /// Get 
        /// </summary>
        /// <returns></returns>
        private string[] GetReaderData()
        {
            if (_Reader == null || _Reader.IsClosed) return null;
            if (_Reader.Read())
            {
                string[] data = new string[_Reader.FieldCount];
                for (int i = 0; i < _Reader.FieldCount; i++)
                {
                    data[i] = _Reader[i].ToString();
                }
                return data;
            }
            else
                return null;
        }

        /// <summary>
        /// Get Next Row from SQL Reader
        /// </summary>
        /// <returns>Straing array with fields</returns>
        private async Task<string[]> GetReaderDataAsync()
        {
            if (_Reader == null || _Reader.IsClosed) return null;
            bool result;
            if (_Reader is SqlDataReader sqlDataReader)
                result =await sqlDataReader.ReadAsync();
            else if (_Reader is MySqlDataReader mysqlDataReader)
                result = await mysqlDataReader.ReadAsync();
            else
                result = _Reader.Read();
            if (result)
            {
                string[] data = new string[_Reader.FieldCount];
                for (int i = 0; i < _Reader.FieldCount; i++)
                {
                    data[i] = _Reader[i].ToString();
                }
                return data;
            }
            else
                return null;
        }


        /// <summary>
        /// Read current line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        public override bool ReadLine()
        {
            _Data = GetReaderData();
            if (_Data == null)
            {
                LastKey = Key;
                Key.SetFromKey(null);
                _EndOfData = true;
                _Data = null;
                return false;
            }
            else
            {
                _RowNumber++;

                LastKey = Key;
                Key.SetValues(_Data);
                if (Key.CompareTo(LastKey) < 0)
                    throw new Errors.BadSortOrderException($"Row {_RowNumber} Key Value {string.Join(",", Key.Columns.Select(x => x.Value.ToString()))}/{string.Join(",", LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                _EndOfData = (_Row == null);
                return true;
            }
        }
        /// <summary>
        /// Read current line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        public override async Task<bool> ReadLineAsync()
        {
            _Data = await GetReaderDataAsync();
            if (_Data==null)
            {
                LastKey = Key;
                Key.SetFromKey(null);
                _EndOfData = true;
                _Data = null;
                return false;
            }
            else
            {
                
                _RowNumber++;

                LastKey = Key;
                Key.SetValues(_Data);
                if (Key.CompareTo(LastKey) < 0)
                    throw new Errors.BadSortOrderException($"Row {_RowNumber} Key Value {string.Join(",", Key.Columns.Select(x => x.Value.ToString()))}/{string.Join(",", LastKey.Columns.Select(x => x.Value.ToString()))} is not sorted by {string.Join(",", Key.ColumnsName)}");
                _EndOfData = (_Row == null);
                return true;
            }
        }

        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override int ReadChunks(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            string[] data;
            int rowNum = 0;
            if (_Reader == null || _Reader.IsClosed) return 0;
            if (buffer.Length < chunkLength)
            {
                throw new IndexOutOfRangeException($"Chunk Row buffer length too small");
            }
            
            
            for (int i = 0; i < chunkLength; i++)
            {
                _RowNumber++;
                data = GetReaderData();

                if (data != null)
                {
                    buffer[i].Data=data;
                    buffer[i].RawContent = _Row;
                    rowNum++;
                }
                else
                {
                    _EndOfData = true;
                    break;
                }
            }
            return rowNum;

        }

        /// <summary>
        /// Read lines for Chunks (Sort)
        /// </summary>
        /// <param name="chunkLength">Number of row to read</param>
        /// <param name="buffer">Buffer to fill</param>
        /// <returns>Number of rows</returns>
        public override async Task<int> ReadChunksAsync(int chunkLength, SortFile.ChunkRow[] buffer)
        {
            string[] data;
            int rowNum = 0;
            if (_Reader == null || _Reader.IsClosed) return 0;
            if (buffer.Length < chunkLength)
            {
                throw new IndexOutOfRangeException($"Chunk Row buffer length too small");
            }


            for (int i = 0; i < chunkLength; i++)
            {
                _RowNumber++;
                data =await GetReaderDataAsync();
                if (data != null)
                {
                    buffer[i].Data = data;
                    buffer[i].RawContent = _Row;
                    rowNum++;
                }
                else
                {
                    _EndOfData = true;
                    break;
                }
            }
            return rowNum;
        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public override string[][] ReadLines(int rowCount)
        {
            string[] data;
            if (_Reader == null || _Reader.IsClosed) return null;
            if (_Buffer.Count < rowCount)
            {
                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for(int i=0;i<rowCount;i++)
            {
                _RowNumber++;
                data = GetReaderData();
                if (data!=null)
                { 
                    _Buffer.Add (data);
                }
                else
                {
                    _EndOfData = true;
                    break;
                }
            }
            return _Buffer.ToArray();
            
        }

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number of row to read</param>
        /// <returns>Data read</returns>
        public override async Task<string[][]> ReadLinesAsync(int rowCount)
        {
            string[] data;
            if (_Reader == null || _Reader.IsClosed) return null;
            if (_Buffer.Count < rowCount)
            {
                _Buffer.Capacity = rowCount;
            }
            _Buffer.Clear();
            for (int i = 0; i < rowCount; i++)
            {
                _RowNumber++;
                data =await GetReaderDataAsync();
                if (data!=null)
                { 
                    _Buffer.Add(data);
                }
                else
                {
                    _EndOfData = true;
                    break;
                }
            }
            return _Buffer.ToArray();

        }

        /// <summary>
        /// Write data into stream
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public override void Write(StreamWriter stream, string data)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Write data into stream
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        public override async Task WriteAsync(StreamWriter stream, string data)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise (Not used for SQL as query must be sorted)</param>
        public override void Open(bool allowSort = true)
        {
            var sqlOption = (Options as SqlConnectorOptions);
            // If file not open (reader not provided)
            if (_Reader == null)
            {
                if (sqlOption.DatabaseType == SqlConnectorOptions.DatabaseTypes.None)
                {
                    _Reader = sqlOption.Command.ExecuteReader();
                    
                }
                else
                {
                    switch(sqlOption.DatabaseType)
                    {
                        case SqlConnectorOptions.DatabaseTypes.MSSQL:
                            _Connection=new SqlConnection(sqlOption.ConnectionString);
                            _Connection.Open();
                            _Command = _Connection.CreateCommand();
                            _Command.CommandText = sqlOption.CommandText;
                            if (sqlOption.Timeout>0) _Command.CommandTimeout = sqlOption.Timeout;
                            _Reader = _Command.ExecuteReader();
                            break;
                        case SqlConnectorOptions.DatabaseTypes.MySQL:
                            _Connection = new MySqlConnection(sqlOption.ConnectionString);
                            _Connection.Open();
                            _Command = _Connection.CreateCommand();
                            _Command.CommandText = sqlOption.CommandText;
                            if (sqlOption.Timeout > 0) _Command.CommandTimeout = sqlOption.Timeout;
                            _Reader = _Command.ExecuteReader();
                            break;

                    }
                }
                _EndOfData = _Reader.IsClosed;
            }
            // Skip n first lines
            if (_Options.Skip>0)
            {
                for(int i=0;i<_Options.Skip;i++)
                {
                    GetReaderData();
                    _RowNumber++;
                }
            }
            // Process Header
            string[] header = new string[_Reader.FieldCount];
            for (int i = 0; i < _Reader.FieldCount; i++) {
                header[i] = _Reader.GetName(i);
            }
            if (header == null || header.Length==0)
                throw new FormatException($"No Header found, file is empty");
            _RowNumber++;
            SetHeader(header,"");
           
            SetKeyValues();
        }


        /// <summary>
        /// Open file
        /// </summary>
        /// <param name="allowSort">true to Allow Sort, false otherwise (Not used for SQL as query must be sorted)</param>
        public override async Task OpenAsync(bool allowSort = true)
        {
            var sqlOption = (Options as SqlConnectorOptions);

            // If file not open (reader not provided)
            if (_Reader == null)
            {
                if (sqlOption.DatabaseType == SqlConnectorOptions.DatabaseTypes.None)
                {
                    _Reader = sqlOption.Command.ExecuteReader();

                }
                else
                {
                    switch (sqlOption.DatabaseType)
                    {
                        case SqlConnectorOptions.DatabaseTypes.MSSQL:
                            var connection = new SqlConnection(sqlOption.ConnectionString);
                            await connection.OpenAsync();
                            var command = connection.CreateCommand();
                            
                            command.CommandText = sqlOption.CommandText;
                            if (sqlOption.Timeout > 0) command.CommandTimeout = sqlOption.Timeout;
                            _Reader =await  command.ExecuteReaderAsync();
                            _Connection=connection;
                            _Command = command;
                            break;
                        case SqlConnectorOptions.DatabaseTypes.MySQL:
                            var mysqlConnection = new MySqlConnection(sqlOption.ConnectionString);
                            await mysqlConnection.OpenAsync();
                            var mySqlCommand = mysqlConnection.CreateCommand();

                            mySqlCommand.CommandText = sqlOption.CommandText;
                            if (sqlOption.Timeout > 0) mySqlCommand.CommandTimeout = sqlOption.Timeout;
                            _Reader = await mySqlCommand.ExecuteReaderAsync();
                            _Connection = mysqlConnection;
                            _Command = mySqlCommand;
                            break;

                    }
                }
                _EndOfData = _Reader.IsClosed;
            }
            // Skip n first lines
            if (_Options.Skip > 0)
            {
                for (int i = 0; i < _Options.Skip; i++)
                {
                    await GetReaderDataAsync();
                    _RowNumber++;
                }
            }
            // Process Header
            if (_Options.HasHeader)
            {
                var header =await GetReaderDataAsync();
                if (header == null)
                    throw new FormatException($"No Header found, file is empty");
                _RowNumber++;
                SetHeader(header, "");
            }
            SetKeyValues();
        }
        /// <summary>
        /// Close file
        /// </summary>
        public override void Close()
        {
            if (_Reader!=null)
            {
                _Reader.Close();
            }
            _Reader = null;
            if (_Connection != null ) { _Connection.Close(); }
            base.Close();
        }

       
        /// <summary>
        /// Get data of current line
        /// </summary>
        /// <returns>Data of current row</returns>
        public override string[] GetData()
        {
            return _Data;
        }
 

        /// <summary>
        /// Clone Connector
        /// </summary>
        /// <param name="filename"></param>
        /// <returns>Cloned Connector</returns>
        public override IMergerConnector Clone(string filename, bool forSort=false)
        {
            var options = _Options.Clone(null,forSort) as SqlConnectorOptions;
            
            var newObj = new SqlConnector(options);
            options.SetConnector(newObj);
            
            return newObj;
        }

        /// <summary>
        /// Define if this connector can be sorted.
        /// return true if can be sorted using Sort function, false otherwise
        /// </summary>
        public override bool CanSort { get { return false; } }
    }
}
