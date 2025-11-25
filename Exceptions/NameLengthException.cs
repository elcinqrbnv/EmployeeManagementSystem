using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management__System.Exceptions
{
    public class NameLengthException : Exception
    {
        public NameLengthException(string message) : base(message) 
        {
        }
    }
}
