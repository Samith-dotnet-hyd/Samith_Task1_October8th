using Samith_Task1_October8th.Models;

namespace Samith_Task1_October8th.Repository
{
    public class EmployRepository :IEmployRepository
    {

        public readonly List<Employee> _employees = new List<Employee>
        {
           new Employee{Id=1,Name="samith",Department="It",MobileNo="6666666666",Email="s@gmail.com"},
           new Employee{Id=2,Name="jayanth",Department="Hr",MobileNo="6666666667",Email="j@gmail.com"}
        };

        public IEnumerable<Employee> GetAllEmployees() => _employees;


        public Employee GetEmployeeById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        public void DeleteEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if(employee != null)
            {
                _employees.Remove(employee);
            }
        }

        
        public IEnumerable<Employee> GetEmployeesByDepartment(string department)=>
            _employees.Where(e => e.Department==department);


        public void UpdateEmployee(Employee employee)
        {
            var existing= _employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.MobileNo = employee.MobileNo;
                existing.Email = employee.Email;
            }
            }

        public void UpdateEmployeeEmail(int id, string email)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == id);
            if (existing != null)
            {
                existing.Email = email;
            }
        }
    }
}
