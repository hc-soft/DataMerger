using System;
using System.Collections.Generic;
using System.IO;
using DataMerger.KeyManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataMerger.Connectors.Options;

namespace DataMerger.Connectors
{
    /// <summary>
    /// Merger Connector interface
    /// </summary>
    public interface IMergerConnector: IComparer<IMergerConnector>
    {
        /// <summary>
        /// Read a line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        bool ReadLine();

        /// <summary>
        /// Read a line
        /// </summary>
        /// <returns>true if ok, false otherwise (EOF)</returns>
        Task<bool> ReadLineAsync();

        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number row to read</param>
        /// <returns>Data read</returns>
        string[][] ReadLines(int rowCount);


        /// <summary>
        /// Read lines
        /// </summary>
        /// <param name="rowCount">Number row to read</param>
        /// <returns>Data read</returns>
        Task<string[][]> ReadLinesAsync(int rowCount);
        
        /// <summary>
        /// Read Chunk data (Used by Sort)
        /// </summary>
        /// <param name="chunkLength">Length of Chunk</param>
        /// <param name="buffer">Buffer</param>
        /// <returns>Number of lines read</returns>
        int ReadChunks(int chunkLength, SortFile.ChunkRow[] buffer);

        /// <summary>
        /// Read Chunk data (Used by Sort) Async
        /// </summary>
        /// <param name="chunkLength">Length of Chunk</param>
        /// <param name="buffer">Buffer</param>
        /// <returns>Number of lines read</returns>
        Task<int> ReadChunksAsync(int chunkLength, SortFile.ChunkRow[] buffer);

        /// <summary>
        /// Open file
        /// </summary>
        void Open(bool sort=true);
        /// <summary>
        /// Open file async
        /// </summary>
        Task OpenAsync(bool sort=true);
        /// <summary>
        /// Close file
        /// </summary>
        void Close();
        /// <summary>
        /// Get data of current row
        /// </summary>
        /// <returns></returns>
        string[] GetData();

        /// <summary>
        /// Get or Set Connector index
        /// </summary>
        int Index { get; set; }
        /// <summary>
        /// Connector Name
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Return Key
        /// </summary>
        Key Key { get; }
        /// <summary>
        /// Fill data object
        /// </summary>
        /// <param name="data">data object to fill</param>
        void FillData(IAddKeyValuePair data);
        /// <summary>
        /// return true if EOF, false otherwise
        /// </summary>
        bool EndOfData { get; }
        /// <summary>
        /// Get column names
        /// </summary>
        ConnectorOptionsHeader[] Columns { get; }
        /// <summary>
        /// Set Key Values
        /// </summary>
        void SetKeyValues();

        /// <summary>
        /// Set Key Values
        /// </summary>
        /// <param name="dataMerger">DataMerger object</param>
        void SetFileMerger(FileMerger fileMerger);

        /// <summary>
        /// Write data into writer
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        void Write(StreamWriter stream, string data);
        /// <summary>
        /// Write data into writer
        /// </summary>
        /// <param name="stream">Stream to write</param>
        /// <param name="data">Data to write</param>
        Task WriteAsync(StreamWriter stream, string data);

        /// <summary>
        /// Write header in writer
        /// </summary>
        /// <param name="writer">Writer to write</param>
        /// <param name="displayName">if true write display name (source+column name, otherwise write column name</param>
        void WriteHeader(StreamWriter writer, bool displayName=false);
        /// <summary>
        /// Write header in writer
        /// </summary>
        /// <param name="writer">Writer to write</param>
        /// <param name="displayName">if true write display name (source+column name, otherwise write column name</param>
        Task WriteHeaderAsync(StreamWriter writer, bool displayName = false);
        /// <summary>
        /// Get current row number in the file
        /// </summary>
        int RowNumber { get; }
        /// <summary>
        /// Get Source
        /// </summary>
        string Source { get; }

        /// <summary>
        /// Clone the connector
        /// </summary>
        /// <param name="filename">new filename</param>
        /// <returns>Cloned connector</returns>
        IMergerConnector Clone(string filename, bool forSort=false);
        /// <summary>
        /// Sort current file and use it
        /// </summary>
        void Sort();
        /// <summary>
        /// Sort current file and use it
        /// </summary>
        Task SortAsync();
        /// <summary>
        /// Define if this connector can be sorted.
        /// return true if can be sorted using Sort function, false otherwise
        /// </summary>
        bool CanSort { get; }
    }
}
