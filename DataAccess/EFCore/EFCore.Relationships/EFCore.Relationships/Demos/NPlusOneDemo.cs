using EFCore.Relationships.Data;
using EFCore.Relationships.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EFCore.Relationships.Demos;

public class NPlusOneDemo
{
    public static void RunDemo()
    {
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite("Data Source=relationships.db")
            .LogTo(Console.WriteLine, LogLevel.Information).Options;

        using var dbContext = new ApplicationDbContext(dbContextOptions);

        {
            // Retrieving all departments without using Include()
            var departments = dbContext.Departments.ToList();

            foreach (var department in departments)
            {
                Console.WriteLine($"Department: {department.Name}");

                // Accessing department.Employees triggers a separate database query for each department
                foreach (var employee in department.Employees)
                {
                    Console.WriteLine($"Employee: {employee.Name}");
                }
            }
        }
        {
            // Solution 1: Eager Loading – retrieve departments and employees in a single SQL query
            var departments = dbContext.Departments.Include(d => d.Employees).ToList();

            foreach (var department in departments)
            {
                Console.WriteLine($"Department: {department.Name}");

                // Employees are already loaded, so no additional query is executed
                foreach (var employee in department.Employees)
                {
                    Console.WriteLine($"Employee: {employee.Name}");
                }
            }

        }
        {
            // Solution 2: Using projection to retrieve only the required data.
            var departments = dbContext.Departments.Select(d => new
                {
                    d.Name,
                    Employees = d.Employees.Select(e => e.Name).ToList()
                })
                .ToList();

            foreach (var department in departments)
            {
                Console.WriteLine($"Department: {department.Name}");

                foreach (var employee in department.Employees)
                {
                    Console.WriteLine($"Employee: {employee}");
                }
            }
        }
        // Note: Be careful when using lzy loading: accessing navigation properties inside loops
        // can lead to the N+1 query problem! If so, we can try one of the solutions above!
    }
}