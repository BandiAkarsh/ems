using EMS.Core.Entities;
using EMS.Core.Enums;
using EMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.Infrastructure.SeedData;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Database.CanConnectAsync())
        {
            // Seed Departments
            if (!await context.Departments.AnyAsync())
            {
                var departments = new List<Department>
                {
                    new() { Name = "IT", Description = "Information Technology", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new() { Name = "HR", Description = "Human Resources", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new() { Name = "Finance", Description = "Finance and Accounting", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new() { Name = "Marketing", Description = "Marketing and Sales", IsActive = true, CreatedAt = DateTime.UtcNow },
                    new() { Name = "Operations", Description = "Operations", IsActive = true, CreatedAt = DateTime.UtcNow }
                };
                context.Departments.AddRange(departments);
            }

            // Seed Employees
            if (!await context.Employees.AnyAsync())
            {
                var itDept = await context.Departments.FirstOrDefaultAsync(d => d.Name == "IT");
                var hrDept = await context.Departments.FirstOrDefaultAsync(d => d.Name == "HR");

                var employees = new List<Employee>
                {
                    new() { FirstName = "Akarsh", LastName = "Bandi", Email = "akarsh@ems.com", Phone = "+1234567890", Designation = "Software Engineer", Salary = 75000m, JoinDate = DateTime.UtcNow, DepartmentId = itDept?.Id, IsActive = true, IsDeleted = false, CreatedAt = DateTime.UtcNow },
                    new() { FirstName = "John", LastName = "Smith", Email = "john@ems.com", Phone = "+1234567891", Designation = "HR Manager", Salary = 65000m, JoinDate = DateTime.UtcNow, DepartmentId = hrDept?.Id, IsActive = true, IsDeleted = false, CreatedAt = DateTime.UtcNow }
                };
                context.Employees.AddRange(employees);
            }

            // Seed Admin User
            if (!await context.Users.AnyAsync())
            {
                var adminEmployee = await context.Employees.FirstOrDefaultAsync(e => e.FirstName == "Akarsh");

                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123", BCrypt.Net.BCrypt.GenerateSalt(12)),
                    Email = "admin@ems.com",
                    Role = UserRole.Admin,
                    EmployeeId = adminEmployee?.Id,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.Users.Add(adminUser);
            }

            await context.SaveChangesAsync();
        }
    }
}