using EFCore.Relationships.Data;
using EFCore.Relationships.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Relationships.Demos;

public class OneToManyDemo
{
    public static void RunDemo(ApplicationDbContext dbContext)
    {
        // Inspecting EF Core conventions for the FK 
        Helper.InspectForeignKeys(dbContext, typeof(Employee));

        // Clears the Change Tracker to avoid using previously tracked entities in the following queries
        dbContext.ChangeTracker.Clear();

        // Saving to Database && retrieving related data

        if (!dbContext.Departments.Any(d => d.Name == "Engineering"))
        {
            var department = new Department
            {
                Name = "Engineering",
                Employees =
                [
                    new Employee { Name = "John Doe" },
                    new Employee { Name = "Jane Doe" },
                    new Employee { Name = "Employee" }
                ]
            };
            dbContext.Departments.Add(department);
            dbContext.SaveChanges();

            Console.WriteLine($"Department created: {department.Name}");
            Console.WriteLine($"Employees created: {department.Employees.Count}");
        }
        {    
            // Include() is used to load related entities as part of the query (Eager Loading).
            // Without Include(), the related collection is not automatically loaded by default.
            var department = dbContext.Departments.Include(d => d.Employees).First(d => d.Name == "Engineering");

            Console.WriteLine($"\nDepartment: {department.Name}");
            foreach (var employee in department.Employees)
            {
                Console.WriteLine($"Employee: {employee.Name}");
            }
        }
        {
            var employee = dbContext.Employees.Include(e => e.Department).First(e => e.Name == "John Doe");

            Console.WriteLine($"\nEmployee: {employee.Name}");
            Console.WriteLine($"Department: {employee.Department.Name}");
        }

    }
}
