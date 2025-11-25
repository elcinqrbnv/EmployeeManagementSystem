using Employee_Management__System.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management__System.Models
{
    public abstract class Person
    {
        public int Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NameEmptyException("Name cannot be empty.");

                if (value.Length < 3 || value.Length > 25)
                    throw new NameLengthException("Name length must be between 3 and 25 characters.");

                _name = value;
            }
        }

        public Person(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public abstract void PrintInfo();
    }
}
