using Microsoft.EntityFrameworkCore;
using CompanyManagementAPI.Models;

namespace CompanyManagementAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>().HasData(
                new Company { Id = 1, Name = "Tech Solutions Inc." },
                new Company { Id = 2, Name = "Global Innovations Ltd." },
                new Company { Id = 3, Name = "Dynamic Systems Co." }
            );

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Engineering", CompanyId = 1 },
                new Department { Id = 2, Name = "Human Resources", CompanyId = 1 },
                new Department { Id = 3, Name = "Marketing", CompanyId = 2 },
                new Department { Id = 4, Name = "Sales", CompanyId = 2 },
                new Department { Id = 5, Name = "R&D", CompanyId = 3 }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FirstName = "Alice", LastName = "Smith", DepartmentId = 1 },
                new Employee { Id = 2, FirstName = "Bob", LastName = "Johnson", DepartmentId = 1 },
                new Employee { Id = 3, FirstName = "Charlie", LastName = "Brown", DepartmentId = 2 },
                new Employee { Id = 4, FirstName = "Diana", LastName = "Prince", DepartmentId = 3 },
                new Employee { Id = 5, FirstName = "Eve", LastName = "Adams", DepartmentId = 3 },
                new Employee { Id = 6, FirstName = "Frank", LastName = "Miller", DepartmentId = 4 },
                new Employee { Id = 7, FirstName = "Grace", LastName = "Davis", DepartmentId = 5 }
            );
        }
    }
}
