using System;
using System.Collections.Generic;
using System.IO;
using DataMerger.Connectors;
using System.Text;

namespace DataMerger.Connectors.Options
{
    public class FixedWidthConnectorOptions : FileConnectorOptions
    {
        public FixedWidthConnectorOptions() : base() { }
        /// <summary>
        /// Get Connector Type
        /// </summary>
        public override ConnectorTypes Type => ConnectorTypes.Fixed;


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
        /// Copy Option object info into this
        /// </summary>
        /// <param name="options">Option object to copy</param>
        protected override void Copy(ConnectorOptions options, bool forSort = false)
        {
            base.Copy(options, forSort);
        }

        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="connector">Destination connector</param>
        /// <returns>New ConnectorOption object</returns>
        public override ConnectorOptions Clone(IMergerConnector connector, bool forSort=false)
        {
            FixedWidthConnectorOptions o = new FixedWidthConnectorOptions();
            o.SetConnector(connector, forSort);
            o.Copy(this,forSort);
            o.Validate(connector, forSort);

            return o;
        }

        public override void Validate(IMergerConnector connector, bool forSort = false)
        {
            base.Validate(connector,forSort);

            if (Source == "")
            {
                if (string.IsNullOrEmpty(Filename))
                {
                    if (!forSort) throw new ArgumentException($"Source must be provided when use FileStream");
                }
                else
                Source = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(Filename));
            }
        }
    }
}
