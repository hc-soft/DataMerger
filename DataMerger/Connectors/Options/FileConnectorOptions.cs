using DataMerger.Connectors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMerger.Connectors.Options
{
    /// <summary>
    /// Manage connector options
    /// </summary>
    public class FileConnectorOptions : ConnectorOptions
    {
        private Dictionary<string, ConnectorOptionsHeader> _Header;
        private ConnectorOptionsHeader[] _Index;
        private string[] _HeaderInput;
        private IMergerConnector _Connector = null;
        protected string _Name = "";

        /// <summary>
        /// Default constructor
        /// </summary>
        public FileConnectorOptions() : base()
        {
            
        }

        /// <summary>
        /// Get or Set Csv File path
        /// </summary>
        public string Filename { get; set; } = "";
        /// <summary>
        /// Get of Set a File stream instead of Filename
        /// </summary>
        public FileStream FileStream { get; set; } = null;

        /// <summary>
        /// Get Name of connection
        /// </summary>
        /// <returns></returns>
        public override void SetName()
        {
            if (string.IsNullOrEmpty(_Name))
            {
                if (!string.IsNullOrEmpty(Source)) _Name = Source;
                else _Name = Path.GetFileName(Filename);
            }
        }


        /// <summary>
        /// Get or Set Logical Name of Connection
        /// </summary>
        public string Name { get { return _Name; } set { _Name = value; } }

        /// <summary>
        /// Type of Connector
        /// </summary>
        public virtual ConnectorTypes Type { get { return ConnectorTypes.None; } }


        /// <summary>
        /// Copy input file in Temp before open it
        /// </summary>
        public bool CopyInTemp { get; set; } = true;

        /// <summary>
        /// Sort File
        /// </summary>
        public bool Sort { get; set; } = false;



        /// <summary>
        /// Validate Options and define associated connector
        /// </summary>
        /// <param name="connector">Connector</param>
        public override void Validate(IMergerConnector connector, bool forSort = false)
        {
            base.Validate(connector, forSort);
        }

        
        /// <summary>
        /// Get Column Count
        /// </summary>
        public int ColumnCount { get { return _Header.Count; } }
        /// <summary>
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected virtual void Copy(ConnectorOptions options, bool forSort=false)
        {
            base.Copy(options, forSort);
            if (options is FileConnectorOptions fileOptions)
            {
                Filename = fileOptions.Filename;
            }
            
        }

        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public virtual ConnectorOptions Clone(IMergerConnector connector, bool forSort=false)
        {
           throw new NotImplementedException();
        }

        
    }
}
