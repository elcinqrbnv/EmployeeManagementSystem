using Employee_Management__System.Exceptions;
using Employee_Management__System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Employee_Management__System.Services
{
    namespace Project.Services
    {
        public class EmployeeService
        {
            private readonly string _filePath = "Data/employees.json";

            private List<Employee> _employees;

            public EmployeeService()
            {
                _employees = LoadFromFile();
            }
            public void AddEmployee(Employee employee)
            {
                if (_employees.Any(e => e.Id == employee.Id))
                    throw new DuplicateEmployeeException($"Employee with ID {employee.Id} already exists.");

                _employees.Add(employee);
                SaveToFile();
            }

            public void RemoveEmployee(int id)
            {
                Employee employee = _employees.FirstOrDefault(e => e.Id == id);

                if (employee == null)
                    throw new EmployeeNotFoundException("Employee not found.");

                _employees.Remove(employee);
                SaveToFile();
            }

            
            public Employee SearchEmployee(int id)
            {
                Employee employee = _employees.FirstOrDefault(e => e.Id == id);

                if (employee == null)
                    throw new EmployeeNotFoundException("Employee not found.");

                return employee;
            }

           
            public void UpdateEmployee(int id, Employee updated)
            {
                Employee existing = SearchEmployee(id);

                existing.Name = updated.Name;
                existing.Position = updated.Position;
                existing.Salary = updated.Salary;
                existing.Department = updated.Department;
                existing.WorkInfo = updated.WorkInfo;

                SaveToFile();
            }

            
            public List<Employee> ListEmployees()
            {
                return _employees;
            }

           
            public List<Employee> SortEmployees(string field)
            {
                return field.ToLower() switch
                {
                    "id" => _employees.OrderBy(e => e.Id).ToList(),
                    "name" => _employees.OrderBy(e => e.Name).ToList(),
                    "hiredate" => _employees.OrderBy(e => e.HireDate).ToList(),
                    "salary" => _employees.OrderBy(e => e.Salary).ToList(),
                    _ => throw new Exception("Invalid sort field.")
                };
            }

            public List<Employee> FilterByName(string name)
            {
                return _employees
                    .Where(e => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            public List<Employee> FilterBySalaryRange(decimal min, decimal max)
            {
                return _employees
                    .Where(e => e.Salary.HasValue &&
                                e.Salary.Value >= min &&
                                e.Salary.Value <= max)
                    .ToList();
            }

           
            private void SaveToFile()
            {
                string json = JsonConvert.SerializeObject(_employees, Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }

            private List<Employee> LoadFromFile()
            {
                try
                {
                    if (!File.Exists(_filePath))
                        return new List<Employee>();

                    string json = File.ReadAllText(_filePath);

                    if (string.IsNullOrWhiteSpace(json))
                        return new List<Employee>();

                    return JsonConvert.DeserializeObject<List<Employee>>(json)
                           ?? new List<Employee>();
                }
                catch
                {
                    throw new Exceptions.FileLoadException("Error loading employee file.");
                }
            }
        }
    }
}
