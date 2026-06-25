using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int id { get; set; }
        [Required]
        public String Name { get; set; }
        public dept Department { get; set; }
        [Required]
        public String Email{ get; set; }
    };
}
