using System;
using System.Collections.Generic;
using System.IO;
using DataMerger.Connectors;
using System.Text;

namespace DataMerger.Connectors.Options
{
    public class CsvConnectorOptions : FileConnectorOptions
    {
        /// <summary>
        /// Initialize Object
        /// </summary>
        public CsvConnectorOptions() : base() { }
        /// <summary>
        /// Get Connector Type
        /// </summary>
        public override ConnectorTypes Type => ConnectorTypes.Csv;



        /// <summary>
        /// Get or Set Delimiter
        /// </summary>
        public char Delimiter { get; set; } = ';';

        /// <summary>
        /// Get or Set If columns are quoted or not : If true, column are quoted (see Quote for Quote character)
        /// </summary>
        public bool Quoted { get; set; } = false;
        /// <summary>
        /// Get or Set Quote character if Quoted is true
        /// </summary>
        public char Quote { get; set; } = '"';


        /// <summary>
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected override void Copy(ConnectorOptions options, bool forSort = false)
        {
            base.Copy(options,forSort);

            if (options is CsvConnectorOptions csvOptions)
            {
                Delimiter = csvOptions.Delimiter;
                Quoted = csvOptions.Quoted;
                Quote = csvOptions.Quote;
            }
        }
        /// <summary>
        /// Validate Options and define associated connector
        /// </summary>
        /// <param name="connector">Connector</param>
        public override void Validate(IMergerConnector connector, bool forSort=false)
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
            base.Validate(connector,forSort);
            if (connector!=null && !(connector is CSVFileConnector)) throw new DataMerger.Errors.BadTypeException($"Connector type is not compliant with Options");
            if (string.IsNullOrEmpty(Filename) && FileStream==null && !forSort) { throw new ArgumentException("Filename property is missing"); }



        }

        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public override ConnectorOptions Clone(IMergerConnector connector,bool forSort=false)
        {
            CsvConnectorOptions o = new CsvConnectorOptions();
            o.Copy(this,forSort);
            o.Validate(connector,forSort);

            return o;
        }
   

    }
}
