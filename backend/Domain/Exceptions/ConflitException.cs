using System;
using System.Collections.Generic;
using System.Text;

namespace FgvVendas.Domain.Exceptions
{
    public class ConflitException : Exception
    {
        public ConflitException(string message) : base(message)
        {
        }
    }
}
