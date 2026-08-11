using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EmployeeManagement.Models
{
    public class AppDBContext:IdentityDbContext<ApplicationUser>
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        { 

        }
        public DbSet<Employee> Employees
        {
            get; set;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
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
                    Name="Khurram",
                    Email="Khurram@gmail.com",
                    Department=dept.Sales
                }
                );
        }
}
}
