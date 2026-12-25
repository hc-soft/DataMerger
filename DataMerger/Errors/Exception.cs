using System;
using System.Collections.Generic;
using System.Text;

namespace DataMerger.Errors
{
    public class BadSortOrderException : Exception
    {
        public BadSortOrderException(string message) : base(message) { }


    }

    public class BadTypeException : Exception
    {
        public BadTypeException(string message) : base(message) { }


    }

    public class SortFileException : Exception
    {
        public SortFileException(string message, Exception inner) : base(message,inner) { }


    }
}
