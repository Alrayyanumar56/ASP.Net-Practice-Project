using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Models
{
    public interface IEmployeeRepository
    {
        Employee GetEmployee(int id);
        IEnumerable<Employee> GetAllEmployee();

        Employee AddEmp(Employee employee);

        Employee DeleteEmp(int id);

        Employee UpdateEmp(Employee UpdateEmp);
    }
}
