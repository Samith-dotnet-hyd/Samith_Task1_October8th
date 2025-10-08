using Samith_Task1_October8th.Models;

namespace Samith_Task1_October8th.Repository
{
    public interface IEmployRepository
    {
        IEnumerable<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetEmployeesByDepartment(string department);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);

        void UpdateEmployeeEmail(int id, string email);
    }
}
