using Employee_Management__System.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management__System.Models
{
    public struct WorkInfo
    {
        public string OfficeNumber { get; }
        public int Floor { get; }

        public WorkInfo(string officeNumber, int floor)
        {
            if (string.IsNullOrWhiteSpace(officeNumber))
                throw new InvalidWorkInfoException("Office number cannot be empty.");

            if (floor <= 0)
                throw new InvalidWorkInfoException("Floor must be greater than zero.");

            OfficeNumber = officeNumber;
            Floor = floor;
        }
    }
}
