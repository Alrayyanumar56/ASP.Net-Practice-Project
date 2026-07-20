using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int id { get; set; }
        [Required]
        [MaxLength(50,ErrorMessage ="Names Max Length cant exceed 50")]
        [Display(Name="Employee Name")]
        public String Name { get; set; }
        [Required]
        public dept? Department { get; set; }
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$",
            ErrorMessage="Invalid Email Format")]
        public String Email{ get; set; }
        public string PhotoPath { get; set; }
    };
}
