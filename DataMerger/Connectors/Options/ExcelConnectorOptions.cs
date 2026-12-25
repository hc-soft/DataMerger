using System;
using System.Collections.Generic;
using System.IO;
using DataMerger.Connectors;
using System.Text;

namespace DataMerger.Connectors.Options
{
    public class ExcelConnectorOptions : FileConnectorOptions
    {
        public ExcelConnectorOptions() : base() { }
        /// <summary>
        /// Get Connector Type
        /// </summary>
        public override ConnectorTypes Type => ConnectorTypes.Excel;
        
       
        /// <summary>
        /// Validate Connector options
        /// </summary>
        /// <param name="connector">Connector</param>
        /// <exception cref="ArgumentException"></exception>
        public override void Validate(IMergerConnector connector, bool forSort = false)
        {
            if (Source == "")
            {
                if (string.IsNullOrEmpty(Filename))
                {
                    if (!forSort) throw new ArgumentException($"Source must be provided when use FileStream");
                }
                else
                    Source = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(Filename));
            }
            
            base.Validate(connector);

            if (string.IsNullOrEmpty(Filename)) { throw new ArgumentException("Filename property is missing"); }

            
        }
        /// <summary>
        /// Get or Set Sheetname (Excel)
        /// </summary>
        public string SheetName { get; set; } = "";

        /// <summary>
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected override void Copy(ConnectorOptions options,bool forSort=false)
        {
            base.Copy(options, forSort);

            if (options is ExcelConnectorOptions excelOptions)
            {
                SheetName = excelOptions.SheetName;
            }
        }

        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public override ConnectorOptions Clone(IMergerConnector connector, bool forSort = false)
        {
            ExcelConnectorOptions o = new ExcelConnectorOptions();
            o.SetConnector(connector,forSort);
            o.Copy(this,forSort);
            o.Validate(connector, forSort);

            return o;
        }
    }
}
