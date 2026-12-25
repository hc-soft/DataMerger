using DataMerger.Connectors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace DataMerger
{
    /// <summary>
    /// Sort a file using Connector for file definition
    /// </summary>
    public class SortFile
    {
        /// <summary>
        /// Use a buffer to instanciate only once
        /// </summary>
        private ChunkRow[] _RowBuffer = null;
        /// <summary>
        /// Manage a row in the chunk
        /// </summary>
        public class ChunkRow : IComparable
        {
            /// <summary>
            /// Connector
            /// </summary>
            private IMergerConnector _Connector;
            /// <summary>
            /// Default constructor
            /// </summary>
            /// <param name="connector">Connector</param>
            public ChunkRow(IMergerConnector connector)
            {
                _Connector = connector;
            }
            /// <summary>
            /// Get or Set Data (string array)
            /// </summary>
            public string[] Data { get; set; }
            /// <summary>
            /// Get or set Raw data content as read in file
            /// </summary>
            public string RawContent { get; set; }
            /// <summary>
            /// Compare a row with another using Key define in connector
            /// </summary>
            /// <param name="obj">oteher object to compare (must be ChunkRow object)</param>
            /// <returns>&lt;0 if this &lt; obj, =0 if this=obj and &gt; if this &gt; obj</returns>
            public int CompareTo(object obj)
            {
                var other = obj as ChunkRow;
                if (other != null)
                    return _Connector.Key.Compare(this.Data, other.Data);
                else
                    throw new ArgumentException($"Can't Compare ChunkRow object and {obj.GetType().Name}");
            }
            /// <summary>
            /// To String
            /// </summary>
            /// <returns>Row information</returns>
            public override string ToString()
            {
                if (RawContent != null)
                    return RawContent;
                else
                    return "";
            }
        }
        /// <summary>
        /// Internal class to manage chunk
        /// </summary>
        private class Chunk
        {
            private ChunkRow[] _RowBuffer = null;
            private IMergerConnector _Connector = null;
            
            /// <summary>
            /// Default constructor
            /// </summary>
            /// <param name="connector"></param>
            public Chunk(IMergerConnector connector, int queueLength)
            {
                Queue = new Queue<ChunkRow>();
                
                _Connector = connector;
                _RowBuffer = new ChunkRow[queueLength];
                for(int i=0;i<queueLength;i++)
                {
                    _RowBuffer[i] = new ChunkRow(connector);
                }
            }
            
            
            /// <summary>
            /// Get or Set sorted file filename
            /// </summary>
            public string Sorted { get; set; }
            /// <summary>
            /// Get or Set chunk index
            /// </summary>
            public int Index { get; set; }
            /// <summary>
            /// Get or Set Queue
            /// </summary>
            public Queue<ChunkRow> Queue { get; private set; }
            /// <summary>
            /// Open current sorted chunk using connector
            /// </summary>
            public void Open()
            {
                _Connector = _Connector.Clone(Sorted,true);
                _Connector.Open(false);
                _Connector.SetKeyValues();
                
            }

            /// <summary>
            /// Open current sorted chunk using connector
            /// </summary>
            public async Task OpenAsync()
            {
                _Connector = _Connector.Clone(Sorted,true);
                await _Connector.OpenAsync(false);
                _Connector.SetKeyValues();
            }

            /// <summary>
            /// Read records
            /// </summary>
            /// <param name="records">Number of records to read</param>
            public void Read(int records)
            {
                var readCount = _Connector.ReadChunks(_RowBuffer.Length, _RowBuffer);
                for (int i = 0; i < readCount; i++)
                {
                    Queue.Enqueue(_RowBuffer[i]);
                }
            }
            /// <summary>
            /// Read records
            /// </summary>
            /// <param name="records">Number of records to read</param>
            public async Task ReadAsync(int records)
            {
                var readCount = await _Connector.ReadChunksAsync(_RowBuffer.Length, _RowBuffer);
                for (int i = 0; i < readCount; i++)
                {
                    Queue.Enqueue(_RowBuffer[i]);
                }
            }
            /// <summary>
            /// Close Chunk
            /// </summary>
            public void Close()
            {
                _Connector.Close();
                Queue = null;
                if (System.IO.File.Exists(Sorted))
                    System.IO.File.Delete(Sorted);
            }
            /// <summary>
            /// Display information
            /// </summary>
            /// <returns>Chunk informations</returns>
            public override string ToString()
            {
                return $"{Index}-{Sorted} ({_Connector.GetType().Name})";
            }

        }
        #region Private properties
       
        private string _OutputFile = "";
        private string _TempFile = "";
        
        private int _ChunkLength=300000;
        private int _QueueBufferLen = 5000;
        private int _RowSorted = 0;
        private List<Chunk> _Chunks = new List<Chunk>();
        private Queue<string> queue = new Queue<string>();
        private IMergerConnector _Connector = null;
        #endregion

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="connector">Connector</param>
        /// <param name="outputFile">Sorted file</param>
        /// <param name="tempFilePattern">Path and pattern for temp files (by default : %TEMP%\chunk-{num}-{step}.tmp). Use {num}, {step} as variables)</param>
        /// <param name="buffer">Buffer length (size of each Chunk)</param>
        public SortFile(IMergerConnector connector,  string outputFile, string tempFilePattern="", int buffer=1000000)
        {
            _Connector = connector;
            if (tempFilePattern == "")
                _TempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "chunk-{num}-{step}.tmp");
            else
            {
                if (!tempFilePattern.Contains("{num}") && !tempFilePattern.Contains("{step}"))
                {
                    tempFilePattern = Path.Combine(tempFilePattern, "chunk-{num}-{step}.tmp");
                }

                _TempFile = tempFilePattern;
            }
            _ChunkLength = buffer;
            
            _OutputFile = outputFile;
        }
        /// <summary>
        /// Sort a File using Connector
        /// </summary>
        /// <param name="connector">Connector for input file</param>
        /// <param name="outputFile">Sorted Output file</param>
        /// <param name="tempFilePattern">Path and pattern for temp files (by default : %TEMP%\chunk-{num}-{step}.tmp). Use {num}, {step} as variables)</param>
        /// <param name="buffer">Buffer length (size of each Chunk)</param>
        /// <returns>Number or rows sorted</returns>
        public static int Sort(IMergerConnector connector,  string outputFile, string tempFilePattern = "", int buffer = 1000000)
        {
            var obj = new SortFile(connector, outputFile, tempFilePattern, buffer);
            return obj.Sort();
        }

        /// <summary>
        /// Sort a File using Connector
        /// </summary>
        /// <param name="connector">Connector for input file</param>
        /// <param name="outputFile">Sorted Output file</param>
        /// <param name="tempFilePattern">Path and pattern for temp files (by default : %TEMP%\chunk-{num}-{step}.tmp). Use {num}, {step} as variables)</param>
        /// <param name="buffer">Buffer length (size of each Chunk)</param>
        /// <returns>Number or rows sorted</returns>
        public static async Task<int> SortAsync(IMergerConnector connector, string outputFile, string tempFilePattern = "", int buffer = 1000000)
        {
            var obj = new SortFile(connector, outputFile, tempFilePattern, buffer);
            return await obj.SortAsync();
        }

        /// <summary>
        /// Sort File
        /// </summary>
        /// <returns>Number or rows sorted</returns>
        public int Sort()
        {
            SplitAndSort();
            MergeTheChunks();
            return _RowSorted;
        }

        /// <summary>
        /// Sort File
        /// </summary>
        /// <returns>Number or rows sorted</returns>
        public async Task<int> SortAsync()
        {
            await SplitAndSortAsync();
            await MergeTheChunksAsync();
            return _RowSorted;
        }

        /// <summary>
        /// Initialize Row Buffer for read
        /// </summary>
        private void InitializeRowBuffer()
        {
            _RowBuffer = new ChunkRow[_ChunkLength+1];
            for (int rIndex = 0; rIndex < _RowBuffer.Length; rIndex++) _RowBuffer[rIndex] = new ChunkRow(_Connector);
        }
        /// <summary>
        /// Read input file, Split it by chunks according to buffer length and sort each chunk and write it in temp
        /// </summary>
        private void SplitAndSort()
        {
            int split_num = 1;
            long rowNumber = 0;
            int rowsInChunk = 0;
            string sortedTempFile = "";
            StreamWriter sw = null;
            
            InitializeRowBuffer();
            _Connector.Open(false);
            while (!_Connector.EndOfData)
            {

                rowNumber++;
                rowsInChunk=_Connector.ReadChunks(_ChunkLength,_RowBuffer);
                if (rowsInChunk>0)
                {
                    Array.Sort(_RowBuffer,0,rowsInChunk,_Connector.Key as IComparer);
                    sortedTempFile = _TempFile.Replace("{num}", split_num.ToString()).Replace("{step}", "sorted");
                    sw = new StreamWriter(sortedTempFile);
                    _Connector.WriteHeader(sw);
                    for (int i =0;i<rowsInChunk;i++)
                    {
                        _Connector.Write(sw, _RowBuffer[i].RawContent);
                    }
                    sw.Close();
                    _Chunks.Add(new Chunk(_Connector,_QueueBufferLen) { Sorted = sortedTempFile, Index = split_num });
                    split_num++;
                        
                }
            }
            _Connector.Close();
            _RowBuffer = null;    
            

        }

        /// <summary>
        /// Read input file, Split it by chunks according to buffer length and sort each chunk and write it in temp
        /// </summary>
        private async Task SplitAndSortAsync()
        {
            int split_num = 1;
            long rowNumber = 0;
            int rowsInChunk = 0;
            string sortedTempFile = "";
            StreamWriter sw = null;

            InitializeRowBuffer();
            await _Connector.OpenAsync();
 
            while (!_Connector.EndOfData)
            {

                rowNumber++;
                rowsInChunk = await _Connector.ReadChunksAsync(_ChunkLength, _RowBuffer);
                if (rowsInChunk > 0)
                {
                    Array.Sort(_RowBuffer, 0, rowsInChunk, _Connector.Key as IComparer);
                    sortedTempFile = _TempFile.Replace("{num}", split_num.ToString()).Replace("{step}", "sorted");
                    sw = new StreamWriter(sortedTempFile);
                    await _Connector.WriteHeaderAsync(sw);
                    for (int i = 0; i < rowsInChunk; i++)
                    {
                        await _Connector.WriteAsync(sw, _RowBuffer[i].RawContent);
                    }
                    sw.Close();
                    _Chunks.Add(new Chunk(_Connector, _QueueBufferLen) { Sorted = sortedTempFile, Index = split_num });
                    split_num++;

                }
            }
            _Connector.Close();
            _RowBuffer = null;


        }

        /// <summary>
        /// Merge all the chunks to produce sorted output file
        /// </summary>
        void MergeTheChunks()
        {
            // Open the files
            foreach(var chunk in _Chunks)
            {
                chunk.Open();
                chunk.Read(_QueueBufferLen);
            }
            
            
            

            // Merge!
            StreamWriter sw = new StreamWriter(_OutputFile);
            _Connector.WriteHeader(sw);
            bool done = false;
            
            Chunk lowestChunk = null;
            string lowest_value;
            while (!done)
            {
               
                // Find the chunk with the lowest value
               
                lowest_value = null;
                lowestChunk = null;
                foreach (var chunk in _Chunks)
                {
                    if (chunk.Queue != null)
                    {
                        if (lowestChunk==null ||
                          _Connector.Key.Compare(
                            chunk.Queue.Peek().Data, lowestChunk.Queue.Peek().Data) < 0)
                        {
                            lowestChunk = chunk;
                            lowest_value = chunk.Queue.Peek().RawContent;
                        }
                    }
                }

                // Was nothing found in any queue? We must be done then.
                if (lowestChunk==null) { done = true; break; }

                // Output it
                _Connector.Write(sw,lowest_value);
                _RowSorted++;
                // Remove from queue
                lowestChunk.Queue.Dequeue();
                // Have we emptied the queue? Top it up
                if (lowestChunk.Queue.Count == 0)
                {
                    lowestChunk.Read(_QueueBufferLen);
                    // Was there nothing left to read?
                    if (lowestChunk.Queue.Count == 0)
                    {
                        lowestChunk.Close();
                    }
                }
            }
            sw.Close();

            // Close and delete the files
            foreach(var chunk in _Chunks)
            {
                chunk.Close();
                
            }
        }

        /// <summary>
        /// Merge all the chunks to produce sorted output file
        /// </summary>
        async Task MergeTheChunksAsync()
        {
            // Open the files
            foreach (var chunk in _Chunks)
            {
                await chunk.OpenAsync();
                await chunk.ReadAsync(_QueueBufferLen);
            }




            // Merge!
            StreamWriter sw = new StreamWriter(_OutputFile);
            await _Connector.WriteHeaderAsync(sw);
            bool done = false;

            Chunk lowestChunk = null;
            string lowest_value;
            while (!done)
            {

                // Find the chunk with the lowest value

                lowest_value = null;
                lowestChunk = null;
                foreach (var chunk in _Chunks)
                {
                    if (chunk.Queue != null)
                    {
                        if (lowestChunk == null ||
                          _Connector.Key.Compare(
                            chunk.Queue.Peek().Data, lowestChunk.Queue.Peek().Data) < 0)
                        {
                            lowestChunk = chunk;
                            lowest_value = chunk.Queue.Peek().RawContent;
                        }
                    }
                }

                // Was nothing found in any queue? We must be done then.
                if (lowestChunk == null) { done = true; break; }

                // Output it
                await _Connector.WriteAsync(sw, lowest_value);
                _RowSorted++;
                // Remove from queue
                lowestChunk.Queue.Dequeue();
                // Have we emptied the queue? Top it up
                if (lowestChunk.Queue.Count == 0)
                {
                    await lowestChunk.ReadAsync(_QueueBufferLen);
                    // Was there nothing left to read?
                    if (lowestChunk.Queue.Count == 0)
                    {
                        lowestChunk.Close();
                    }
                }
            }
            sw.Close();

            // Close and delete the files
            foreach (var chunk in _Chunks)
            {
                chunk.Close();

            }
        }


    }
}
