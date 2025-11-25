using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management__System.Exceptions
{
    public class NameEmptyException : Exception
    {
        public NameEmptyException(string message) : base(message) 
        { 
        }
    }
}
