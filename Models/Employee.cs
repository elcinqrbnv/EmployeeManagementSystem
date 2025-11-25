using Employee_Management__System.Exceptions;
using Employee_Management__System.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management__System.Models
{
    public class Employee : Person, IPrintable
    {
        public Position Position { get; set; }
        private decimal _salary;
        public decimal? Salary
        {
            get => _salary;
            set
            {
                if (value.HasValue && value <= 0)
                    throw new InvalidSalaryException("Salary must be greater than zero.");

                _salary = (decimal)value;
            }
        }

        private string _department;

        public Employee(int id, string name) : base(id, name)
        {
        }

        public string Department
        {
            get => _department;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NameEmptyException("Department cannot be empty.");

                if (value.Length < 5 || value.Length > 6)
                    throw new NameLengthException("Department length must be minimum 5 character.");

                _department = value;
            }
        }

        public DateTime HireDate { get; }

        public WorkInfo WorkInfo { get; set; }

        public Employee (int id, string name, Position? position,  decimal? salary, string department, WorkInfo workInfo, DateTime HireDate)
        : base ( id,  name)
        {
            Position = (Position)position;
            Salary = salary;
            Department = department;
            WorkInfo = workInfo;
            this.HireDate = HireDate;
        }



        public override void PrintInfo()
        {
            throw new NotImplementedException();
        }      


    }
}

