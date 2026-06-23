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

        public IEnumerable<Employee> GetAllEmployee()
        {
            return _employees;
        }

        Employee IEmployeeRepository.GetEmployee(int id)
        {
            return _employees.FirstOrDefault(e=> e.id==id);
        }
    }
}
