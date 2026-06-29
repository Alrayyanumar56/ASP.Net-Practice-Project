using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Models
{
    public class SQLEmployeeRepository : IEmployeeRepository
    {
        private readonly AppDBContext context;
        public SQLEmployeeRepository(AppDBContext context)
        {
            this.context=context;
        }
        public Employee AddEmp(Employee employee)
        {
            context.Employees.Add(employee);
            context.SaveChanges();
            return employee;
        }

        public Employee DeleteEmp(int id)
        {
            Employee DeleteEmp = context.Employees.Find(id);
            if (DeleteEmp != null)
            {
                context.Employees.Remove(DeleteEmp);
                context.SaveChanges();
            }
            return DeleteEmp;
        } 

        public IEnumerable<Employee> GetAllEmployee()
        {
            return context.Employees;
        }

        public Employee GetEmployee(int id)
        {
            Employee emp = context.Employees.Find(id);
            return emp;
        }
        

        public Employee UpdateEmp(Employee UpdateEmp)
        {
            context.Employees.Find(UpdateEmp);
            if(UpdateEmp != null)
            {
                context.Employees.Update(UpdateEmp); 
                context.SaveChanges();
            }
            return UpdateEmp;
        }
    }
}
