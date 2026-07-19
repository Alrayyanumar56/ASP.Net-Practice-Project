using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Models
{
    public static class ModelBuilderExtensions
    {
        public static void Seed (this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    id = 1,
                    Name = "Rose",
                    Email = "Rose@gmail.com",
                    Department = dept.IT
                },
                new Employee
                {
                    id = 2,
                    Name = "Khurram",
                    Email = "Khurram@gmail.com",
                    Department = dept.Sales
                }
                );
        }
    }
}
