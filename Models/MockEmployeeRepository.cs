namespace EmployeeManagement.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {
        private List<Employee> _employeesList;

        public MockEmployeeRepository() 
        {
            _employeesList = new List<Employee>()
            {
                new Employee() {id=1,name="Ali",Department="IT",Email="Nigger@gmail.com"},
                new Employee() {id=2,name="Ahmed",Department="HR",Email="Nigger2@gmail.com"},
                new Employee() {id=3,name="Sara",Department="Sales",Email="Nigger3@gmail.com"},
                new Employee() {id=4,name="Shahid",Department="Marketing",Email="Nigger4@gmail.com"}
            };
        }
        public Employee GetEmployee(int id)
        {
            return _employeesList.FirstOrDefault(e=> e.id== id);
        }
    }
}
