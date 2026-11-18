using EFCore.Relationships.Data;
using EFCore.Relationships.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Relationships.Demos;

public class OneToOneDemo
{
    public static void RunDemo(ApplicationDbContext dbContext)
    {
        Helper.InspectForeignKeys(dbContext, typeof(EmployeeProfile));

        dbContext.ChangeTracker.Clear();

        // Saving to the DB and retrieving data
        {
            var department = new Department
            {
                Name = "Profiles Department"
            };
            var employeeWithProfile = new Employee
            {
                Name = "Employee with profile",
                Department = department,
                Profile = new EmployeeProfile
                {
                    Biography = "Software Engineer"
                }
            };
            var employeeWithoutProfile = new Employee
            {
                Name = "Employee without Profile",
                Department = department,
            };

            dbContext.Employees.AddRange(employeeWithProfile, employeeWithoutProfile);
            dbContext.SaveChanges();
     
            // Include() loads the related profile (Eager Loading).
            var employee1 = dbContext.Employees.Include(e => e.Profile)
                .Single(e => e.Id == employeeWithProfile.Id);

            Console.WriteLine($"\nEmployee: {employee1.Name}");
            Console.WriteLine($"Profile: {employee1.Profile?.Biography}");

            var employee2 = dbContext.Employees.Include(e => e.Profile)
                .Single(e => e.Id == employeeWithoutProfile.Id);

            Console.WriteLine($"\nEmployee: {employee2.Name}");
            Console.WriteLine($"Profile: {employee2.Profile?.Biography ?? "No profile"}");
        }
    }
}
