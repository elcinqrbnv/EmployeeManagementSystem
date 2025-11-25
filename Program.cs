using Employee_Management__System.Exceptions;
using Employee_Management__System.Models;
using System.Xml;
using System.Text.Json;
using Newtonsoft.Json;


namespace Employee_Management__System
{
    internal class Program
    {
        static void Main(string[] args)
        { }
            public class EmployeeService
        {
            private List<Employee> _employees = new List<Employee>();
            private readonly string _filePath;

            public EmployeeService(string filePath)
            {
                _filePath = filePath;
                LoadFromFile();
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
                var emp = _employees.FirstOrDefault(e => e.Id == id);

                if (emp == null)
                    throw new EmployeeNotFoundException($"Employee with ID {id} not found.");

                _employees.Remove(emp);
                SaveToFile();
            }

            public Employee SearchEmployee(int id)
            {
                var emp = _employees.FirstOrDefault(e => e.Id == id);

                if (emp == null)
                    throw new EmployeeNotFoundException($"Employee with ID {id} not found.");

                return emp;
            }

            public void UpdateEmployee(Employee updated)
            {
                var emp = _employees.FirstOrDefault(e => e.Id == updated.Id);

                if (emp == null)
                    throw new EmployeeNotFoundException($"Employee with ID {updated.Id} not found.");

                emp.Name = updated.Name;
                emp.Position = updated.Position;
                emp.Salary = updated.Salary;
                emp.Department = updated.Department;
                emp.WorkInfo = updated.WorkInfo;

                SaveToFile();
            }

            public List<Employee> ListEmployees()
            {
                return _employees;
            }

            public List<Employee> SortEmployees(string field)
            {
                field = field.ToLower();

                return field switch
                {
                    "id" => _employees.OrderBy(e => e.Id).ToList(),
                    "name" => _employees.OrderBy(e => e.Name).ToList(),
                    "hiredate" => _employees.OrderBy(e => e.HireDate).ToList(),
                    "salary" => _employees.OrderBy(e => e.Salary).ToList(),
                    _ => _employees
                };
            }

            public List<Employee> FilterEmployees(string nameFilter, decimal? minSalary, decimal? maxSalary)
            {
                var query = _employees.AsQueryable();

                if (!string.IsNullOrWhiteSpace(nameFilter))
                    query = query.Where(e => e.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));

                if (minSalary.HasValue)
                    query = query.Where(e => e.Salary >= minSalary);

                if (maxSalary.HasValue)
                    query = query.Where(e => e.Salary <= maxSalary);

                return query.ToList();
            }

            public void SaveToFile()
            {
                string json = JsonConvert.SerializeObject(_employees, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }

            public void LoadFromFile()
            {
                if (!File.Exists(_filePath))
                {
                    _employees = new List<Employee>();
                    return;
                }

                try
                {
                    string json = File.ReadAllText(_filePath);
                    var list = JsonConvert.DeserializeObject<List<Employee>>(json);
                    _employees = list ?? new List<Employee>();
                }
                catch
                {
                    throw new System.IO.FileLoadException("Failed to load employees.json");
                }
            }
        }
    }
    }

