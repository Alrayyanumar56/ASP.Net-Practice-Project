using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {
        private List<Employee> _employees;

        public MockEmployeeRepository() 
        {
            _employees = new List<Employee>()
            {
                new Employee(){id=1,Name="Ali",Department=dept.IT,Email="aryanumar56@gmail.com"},
                new Employee(){id=2,Name="Ahmed",Department=dept.HR,Email="aryanumar567@gmail.com"},
                new Employee(){id=3,Name="Sara",Department=dept.Sales,Email="aryanumar5678@gmail.com"},
                new Employee(){id=4,Name="Aqeel",Department=dept.Marketing,Email="aryanumar56789@gmail.com"}
            };
        }

        public Employee AddEmp(Employee employee)
        {
            employee.id = _employees.Max(e=> e.id) + 1;
            _employees.Add(employee);
            return employee;
        }

        public Employee DeleteEmp(int id)
        {
            Employee DeleteEmp = _employees.FirstOrDefault(e => e.id == id);
            if (DeleteEmp!=null)
            {
                _employees.Remove(DeleteEmp);
            }
            return DeleteEmp;
        }

        public IEnumerable<Employee> GetAllEmployee()
        {
            return _employees;
        }

        public Employee UpdateEmp(Employee Emp)
        {
            Employee UpdateEmp = _employees.FirstOrDefault(e => e.id==Emp.id);
            if (UpdateEmp != null)
            {
                UpdateEmp.Name = Emp.Name;
                UpdateEmp.Email = Emp.Email;
                UpdateEmp.Department = Emp.Department;
                UpdateEmp.id = Emp.id;
            }
            return UpdateEmp;
        }

        Employee IEmployeeRepository.GetEmployee(int id)
        {
            return _employees.FirstOrDefault(e=> e.id==id);
        }
    }
}
