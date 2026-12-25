using DataMerger.Connectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataMerger.KeyManagement;
using DataMerger.Errors;
using DataMerger.Connectors.Options;
using System.IO;

namespace DataMerger
{
     /// <summary>
     /// Interface for object handling Data
     /// </summary>
    public interface IAddKeyValuePair
    {
        /// <summary>
        /// Set a value
        /// </summary>
        /// <param name="key">Column name</param>
        /// <param name="value">Value</param>
        void Add(string key, string value);
    }
    /// <summary>
    /// Manage Merge of files
    /// </summary>
    public class FileMerger:IDisposable
    {
        #region Private properties

        private List<IMergerConnector> _Connectors = new List<IMergerConnector>();
        private List<IMergerConnector> _ActiveConnectors = new List<IMergerConnector>() ;
        private List<int> _ConnectorEndOfData = new List<int>();
        private DataManager _Data = null;
        private Key _CurrentKey = null;
        //private int _CurrentIndex = 0;
        private bool _EndOfData = false;
        
        #endregion
        /// <summary>
        /// Default constructor
        /// </summary>
        public FileMerger()
        {
            _Data = new DataManager(this);
        }
        /// <summary>
        /// Add a connector (file)
        /// </summary>
        /// <param name="connector">Connector to add</param>
        public void AddConnector(IMergerConnector connector)
        {
            if (_Connectors.Any(x => x == connector))
                throw new ArgumentException($"Connector {connector.GetType().Name}({connector.Name}) already added in the list");
            connector.Index=_Connectors.Count+1;
            connector.SetFileMerger(this);
            _Connectors.Add(connector);
        }

        /// <summary>
        /// Add a connector from JSON ConnectorOption object
        /// </summary>
        /// <param name="json">JSON Object</param>
        /// <exception cref="BadTypeException">Type not supported</exception>
        public void AddConnector(string json)
        {
            var option=ConnectorOptions.OptionFromJson(json);
            if (option != null)
            {
                var conn = Create(option);
                if (conn != null)
                    AddConnector(conn);
                else
                    throw new BadTypeException($"Type {option.Type} not supported");
            }
        }
        /// <summary>
        /// Add Connectors
        /// </summary>
        /// <param name="connectors">List of connectors</param>
        public void AddConnectors(IMergerConnector[] connectors)
        {
            foreach(var connector in connectors)
            {
                _Connectors.Add(connector);
            }
        }

        /// <summary>
        /// Add Connectors from JSON ConnectorOption objects list
        /// </summary>
        /// <param name="json">ConnectorOptions JSON List</param>
        public void AddConnectors(string json)
        {
            var optionList= ConnectorOptions.ListFromJson(json);
            foreach(var option in optionList)
            {
                var connector= Create(option);
                AddConnector(connector);
            }
        }

        /// <summary>
        /// Create a Connector from Option object
        /// </summary>
        /// <param name="options">Option object</param>
        /// <returns>Connector</returns>
        public static BaseConnector Create(ConnectorOptions options)
        {
            return BaseConnector.Create(options);
        }

        /// <summary>
        /// Get Data of current row
        /// </summary>
        public DataManager Data {  get { return _Data; } }

        /// <summary>
        /// Open files (each connector) and read first line
        /// </summary>
        public void Open()
        {
            foreach(var conn in _Connectors)
            {
                try
                {
                    conn.Open();     // Open the connector
                    _ActiveConnectors.Add(conn);    // Add it in ActiveConnector list
                    AddColumns(conn);               // Add columns of connector to global list
                    
                    conn.ReadLine();                // Read first line
                    // Handle Key and define if it's lower (CurrentKey contain min Key for all opened connectors)
                    if (_CurrentKey == null)
                    {
                        _CurrentKey = conn.Key.Clone();
                        _CurrentKey.SetFromKey(conn.Key);

                    }
                    else if (conn.Key.CompareTo(_CurrentKey) < 0)
                    {
                        _CurrentKey.SetFromKey(conn.Key);
                    }
                }
                catch(Exception ex)
                {
                    throw new ApplicationException($"Error opening #{conn.Index} '{conn.Name}' {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Open files (each connector) and read first line
        /// </summary>
        public async Task OpenAsync()
        {
            foreach (var conn in _Connectors)
            {
                try
                {
                    await conn.OpenAsync();     // Open the connector
                    _ActiveConnectors.Add(conn);    // Add it in ActiveConnector list
                    AddColumns(conn);               // Add columns of connector to global list
                    

                    await conn.ReadLineAsync();                // Read first line
                    // Handle Key and define if it's lower (CurrentKey contain min Key for all opened connectors)
                    if (_CurrentKey == null)
                    {
                        _CurrentKey = conn.Key.Clone();
                        _CurrentKey.SetFromKey(conn.Key);

                    }
                    else if (conn.Key.CompareTo(_CurrentKey) < 0)
                    {
                        _CurrentKey.SetFromKey(conn.Key);
                    }
                }
                catch (Exception ex)
                {
                    throw new ApplicationException($"Error opening #{conn.Index} '{conn.Name}' {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Add columns of an opened connector to the global list and flag those used as Key
        /// </summary>
        /// <param name="conn">Opened connector</param>
        private void AddColumns(IMergerConnector conn)
        {
            _Data.AddColumns(conn.Columns);
            foreach (var key in conn.Key.Columns)
            {
                var item = _Data.GetItem(key.ColumnName);
                if (item != null) item.IsKey = true;
            }
        }

        /// <summary>
        /// Close all connectors
        /// </summary>
        public void Close()
        {
            foreach (var conn in _Connectors)
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Read and Synchronize row of different connectors
        /// </summary>
        /// <returns>true if data read , false if all file reach EOF</returns>
        public bool ReadLine()
        {
            IMergerConnector conn;
            
            bool result = false;
            Key minKey = null;
            _EndOfData = true;
            for(int i=0;i<_ActiveConnectors.Count;i++)
            {
                
                conn = _ActiveConnectors[i];
                
                try
                {
                    
                    while (!conn.EndOfData && conn.Key.CompareTo(_CurrentKey) <= 0)
                    {
                        result = conn.ReadLine();
                    }
                    if (!conn.EndOfData)
                    {
                        if (minKey == null || conn.Key.CompareTo(minKey) < 0)
                        {
                            minKey = conn.Key;
                        }
                        _EndOfData = false;
                    }
                    else
                    {
                        _ConnectorEndOfData.Add(i);
                    }
                }
                catch(BadSortOrderException)
                {
                    throw;
                }
                catch(Exception ex)
                {
                    throw new ApplicationException($"Error reading line for connector #{conn.Index} '{conn.Name}' {ex.Message}", ex);
                }
                
            }

            if (!_EndOfData)
            {
                _CurrentKey.SetFromKey(minKey); // Define current Key
                _Data.IncrementIndex();     // Increment Result index

                // Clean end of data connector 
                if (_ConnectorEndOfData.Count > 0)
                {
                    _ConnectorEndOfData.Reverse();
                    foreach (var index in _ConnectorEndOfData)
                    {
                        _ActiveConnectors.RemoveAt(index);
                    }
                    _ConnectorEndOfData.Clear();
                }
            }
            return !_EndOfData;
        }

        /// <summary>
        /// Read and Synchronize row of different connectors
        /// </summary>
        /// <returns>true if data read , false if all file reach EOF</returns>
        public async Task<bool> ReadLineAsync()
        {
            IMergerConnector conn;

            bool result = false;
            Key minKey = null;
            _EndOfData = true;
            for (int i = 0; i < _ActiveConnectors.Count; i++)
            {
                conn = _ActiveConnectors[i];
                try
                {
                   
                    while (!conn.EndOfData && conn.Key.CompareTo(_CurrentKey) <= 0 )
                    {
                        result = await conn.ReadLineAsync();
                    }
                    if (!conn.EndOfData)
                    {
                        if (minKey == null || conn.Key.CompareTo(minKey) < 0)
                        {
                            minKey = conn.Key;
                        }
                        _EndOfData = false;
                    }
                    else
                    {
                        _ConnectorEndOfData.Add(i);
                    }
                }
                catch (BadSortOrderException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new ApplicationException($"Error reading line for connector #{conn.Index} '{conn.Name}' {ex.Message}", ex);
                }

            }

            if (!_EndOfData)
            {
                _CurrentKey.SetFromKey(minKey); // Define current Key
                _Data.IncrementIndex();     // Increment Result index

                // Clean end of data connector 
                if (_ConnectorEndOfData.Count > 0)
                {
                    _ConnectorEndOfData.Reverse();
                    foreach (var index in _ConnectorEndOfData)
                    {
                        _ActiveConnectors.RemoveAt(index);
                    }
                    _ConnectorEndOfData.Clear();
                }
            }
            return !_EndOfData;
        }

        /// <summary>
        /// Fill current row data
        /// </summary>
        public void FillData()
        {
            foreach(var conn in _Connectors)
            {
                try
                {
                    if (!conn.EndOfData)
                    {
                        if (conn.Key.CompareTo(_CurrentKey) == 0)
                            conn.FillData(_Data);
                    }
                }catch(Exception ex)
                {
                    throw new ApplicationException($"Error fill data for connector #{conn.Index} '{conn.Name}' {ex.Message}", ex);
                }
            }
        }
        /// <summary>
        /// End of File 
        /// </summary>
        public bool EndOfData {  get { return _EndOfData; } }
        /// <summary>
        /// Get current data
        /// </summary>
        /// <param name="all">if true return All else return only not null values</param>
        /// <returns>Array of value read</returns>
        public DataItem[] GetData(bool all=true) { return _Data.GetData(all); }
        /// <summary>
        /// Dispose object
        /// </summary>
        public void Dispose()
        {
            Close();
        }

        /// <summary>
        /// Get column names
        /// </summary>
        public string[] Columns
        {
            get
            {
                return _Data.Columns;
            }
        }
        /// <summary>
        /// Display FileMerger info
        /// </summary>
        /// <returns>String reprenting FileMerger object</returns>
        public override string ToString()
        {
            string key = "";
            string line = "";
            if (_CurrentKey != null) key=$" [{string.Join(",", _CurrentKey.Values)}]";
            if (_Data.CurrentIndex >= 0) line = $" Current Line {_Data.CurrentIndex}";
            else line = "Not opened";
            return $"FileMerger [{_Connectors.Count} Connector(s)] - {line}{key}";
        }

        /// <summary>
        /// Merge input files and put result in CSV File
        /// </summary>
        /// <param name="json">List of Connectors/Input Files</param>
        /// <param name="outputFile">Path of Output File</param>
        /// <param name="separator">Separator ( , by default)</param>
        /// <param name="quote">Quote ( " by default)</param>
        /// <returns>Number of row written</returns>
        public static int Merge(string json, string outputFile, string separator=",", string quote="\"")
        {
            int rows=0;
            string tempFile = Path.GetTempFileName();
            var merger = new FileMerger();
            try
            {
                merger.AddConnectors(json);
                merger.Open();
                using (var writer = File.CreateText(tempFile))
                {
                    // Write header
                    writer.WriteLine(string.Join(separator, merger.Columns.Select(x => $"{quote}{x}{quote}")));
                    // Read lines
                    while (!merger.EndOfData)
                    {

                        // Fill Data
                        merger.FillData();

                        // Write merged data
                        writer.WriteLine(string.Join(separator, merger.GetData().Select(x => $"{quote}{x.Value}{quote}")));
                        rows++;

                        // Read Next Line
                        merger.ReadLine();


                    }
                }
                if (File.Exists(tempFile)) File.Move(tempFile,outputFile);
                else if (rows>0) 
                {
                    throw new ApplicationException($"Output File not generated");
                }
                

            }
            catch (Exception err)
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                throw;
            }
            finally
            {
                merger.Close();
            }
            return rows;
        }

        /// <summary>
        /// Merge input files and put result in CSV File
        /// </summary>
        /// <param name="json">List of Connectors/Input Files</param>
        /// <param name="outputFile">Path of Output File</param>
        /// <param name="separator">Separator ( , by default)</param>
        /// <param name="quote">Quote ( " by default)</param>
        /// <returns>Number of row written</returns>
        public static async Task<int> MergeAsync(string json, string outputFile, string separator = ",", string quote = "\"")
        {
            int rows = 0;
            string tempFile = Path.GetTempFileName();
            var merger = new FileMerger();
            try
            {
                merger.AddConnectors(json);
                await merger.OpenAsync();
                using (var writer = File.CreateText(tempFile))
                {
                    // Write header
                    await writer.WriteLineAsync(string.Join(separator, merger.Columns.Select(x => $"{quote}{x}{quote}")));
                    // Read lines
                    while (!merger.EndOfData)
                    {

                        // Fill Data
                        merger.FillData();

                        // Write merged data
                        await writer.WriteLineAsync(string.Join(separator, merger.GetData().Select(x => $"{quote}{x.Value}{quote}")));
                        rows++;

                        // Read Next Line
                        await merger.ReadLineAsync();


                    }
                }
                if (File.Exists(tempFile)) File.Move(tempFile, outputFile);
                else if (rows > 0)
                {
                    throw new ApplicationException($"Output File not generated");
                }


            }
            catch (Exception)
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                throw;
            }
            finally
            {
                merger.Close();
            }
            return rows;
        }
    }
}
