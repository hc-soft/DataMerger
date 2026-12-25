using DataMerger.KeyManagement;
using System;
using System.Collections.Generic;
using System.IO;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using DataMerger.Connectors.Options;

namespace DataMerger.Connectors
{


    /// <summary>
    /// Base class for File connector
    /// </summary>
    public class FileConnector : BaseConnector, IDisposable
    {
        protected string _Filename = "";
        protected Stream _Stream=null;
        protected string _SortedFile = "";
        protected string _TempFilename = "";

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="options">Options</param>
        public FileConnector(FileConnectorOptions options=null)
        {
            
            _Filename = options.Filename;
            if (string.IsNullOrEmpty(Name))
            {
                if (!string.IsNullOrEmpty(Source)) Name = Source;
                else Name = Path.GetFileName(_Filename);
            }
            SetOptions(options);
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
        /// Return true if this is a File connector, false otherwise
        /// </summary>
        public override bool IsFile => true;


        /// <summary>
        /// Get or Set Connector Name
        /// </summary>
        public override string Name { 
            get 
            {
                if (!string.IsNullOrEmpty(_Options.Name)) return _Options.Name;
                else if (!string.IsNullOrEmpty(_Filename)) return Path.GetFileName(_Filename);
                else return $"#{Index}";
            } 
            set
            {
                _Options.Name = value;  
            }
        }

        /// <summary>
        /// Set Option to object
        /// </summary>
        /// <param name="options">Options</param>
        /// <exception cref="ArgumentException"></exception>
        private void SetOptions( ConnectorOptions options )
        {
            if (options != null)
            {
                _Options = options;

            }
            else
                _Options = new ConnectorOptions();
            _Options.SetConnector(this);

            if (!_Options.HasHeader)
            {
                if (_Options.Header == null)
                    throw new ArgumentException($"HasHeader is false but Header was not provided");
            }


            if (_Options.Source == "")
            {

                if (string.IsNullOrEmpty(_Filename))
                    throw new ArgumentException($"Source must be provided when use FileStream");
                _Options.Source = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(_Filename));
            }

            if (!string.IsNullOrEmpty(_Options.Name))
            {
                Name=_Options.Name;
            }

        }



        /// <summary>
        /// Return Filename to open (Tempfile , sorted or source)
        /// </summary>
        public async Task<string> FileToOpenAsync()
        {
                
            if (_SortedFile != "" && File.Exists(_SortedFile)) return _SortedFile;
            if ((_Options as FileConnectorOptions).CopyInTemp && _TempFilename=="")
            {
                _TempFilename = Path.GetTempFileName();
                if (File.Exists(_TempFilename)) File.Delete(_TempFilename);
                if (_Stream != null)
                {
                    using (var fd = new FileStream(_TempFilename, FileMode.Create))
                    {
                        await _Stream.CopyToAsync(fd);
                    }
                }
                else
                {
                    using (var fi = File.OpenRead(_Filename))
                    using (var fd = new FileStream(_TempFilename, FileMode.Create))
                    {
                        await fi.CopyToAsync(fd);
                    }
                }
            }
            if (_TempFilename != "" && File.Exists(_TempFilename)) return _TempFilename;
            return _Filename;
            
        }

        /// <summary>
        /// Return Filename to open (Tempfile , sorted or source)
        /// </summary>
        public string FileToOpen()
        {

            if (_SortedFile != "" && File.Exists(_SortedFile)) return _SortedFile;
            if ((_Options as FileConnectorOptions).CopyInTemp && _TempFilename == "")
            {
                _TempFilename = Path.GetTempFileName();
                if (_Stream != null)
                {
                    if (File.Exists(_TempFilename)) File.Delete(_TempFilename);
                    using (var fd = new FileStream(_TempFilename, FileMode.Create))
                    {
                        _Stream.CopyTo(fd);
                    }
                }
                else
                    File.Copy(_Filename, _TempFilename,true);
            }
            if (_TempFilename != "" && File.Exists(_TempFilename)) return _TempFilename;
            return _Filename;

        }

        /// <summary>
        /// Get Stream (Open it if Filename provided and not opened)
        /// </summary>
        public Stream Stream 
        {  
            get 
            {  
                if (_Stream==null)
                {
                    if (!string.IsNullOrEmpty(_Filename))
                        _Stream = File.Open(_Filename, FileMode.Open);
                    else
                        throw new ArgumentException($"No file or Stream provided");
                }
                return _Stream; 
            } 
        }

        /// <summary>
        /// Close file
        /// </summary>
        public override void Close()
        {
            if (_Stream != null) _Stream.Close();
            if (File.Exists(_SortedFile)) File.Delete(_SortedFile);
            if (File.Exists(_TempFilename)) File.Delete(_TempFilename);
        }

        public new void Dispose()
        {
            Close();
        }


        /// <summary>
        /// Sort current file and use it
        /// </summary>
        public void Sort()
        {
            if (!CanSort) throw new NotImplementedException($"Sort is not implemented for this connector");
            var sortedFile = Path.GetTempFileName();
            
            SortFile.Sort(this, sortedFile);
            Close();
            _SortedFile = sortedFile;
        }
        /// <summary>
        /// Sort current file and use it
        /// </summary>
#pragma warning disable CS1998 // Cette méthode async n'a pas d'opérateur 'await' et elle s'exécutera de façon synchrone
        public async Task SortAsync()
#pragma warning restore CS1998 // Cette méthode async n'a pas d'opérateur 'await' et elle s'exécutera de façon synchrone
        {
            if (!CanSort) throw new NotImplementedException($"Sort is not implemented for this connector");
            var sortedFile = Path.GetTempFileName();
            SortFile.Sort(this, sortedFile);
            Close();
            _SortedFile = sortedFile;
        }



    }
}
