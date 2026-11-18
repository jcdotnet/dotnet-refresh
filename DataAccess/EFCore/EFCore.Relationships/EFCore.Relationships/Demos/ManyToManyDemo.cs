using EFCore.Relationships.Data;
using EFCore.Relationships.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Relationships.Demos;

public class ManyToManyDemo
{
    public static void RunDemo(ApplicationDbContext dbContext)
    {
        Helper.InspectSkipNavigations(dbContext, typeof(Employee));

        dbContext.ChangeTracker.Clear();

        // Retrieving employees from the DB
        var john = dbContext.Employees.First(e => e.Name == "John Doe");
        var jane = dbContext.Employees.First(e => e.Name == "Jane Doe");
        var unnamed = dbContext.Employees.First(e => e.Name == "Employee");

        // Creating projects
        if (!dbContext.Projects.Any(p => p.Name == "Web API"))
        {
            var webApiProject = new Project
            {
                Name = "Web API",
                Employees = [john, jane]
            };
            dbContext.Projects.Add(webApiProject);
        }
        if (!dbContext.Projects.Any(p => p.Name == "Data Access"))
        {
            var dataAccessProject = new Project
            {
                Name = "Data Access",
                Employees = [john, unnamed]
            };
            dbContext.Projects.Add(dataAccessProject);
        }

        //dbContext.Projects.AddRange(webApiProject, dataAccessProject);
        dbContext.SaveChanges();

        // Retrieving a proyect and the related employees
        dbContext.ChangeTracker.Clear();

        var project = dbContext.Projects.Include(p => p.Employees).First(p => p.Name == "Web API");

        Console.WriteLine($"\nProject: {project.Name}");

        foreach (var projectEmployee in project.Employees)
        {
            Console.WriteLine($"Employee: {projectEmployee.Name}");
        }

        // Retrieving an employee and the related projects
        var employee = dbContext.Employees.Include(e => e.Projects).First(e => e.Name == "John Doe");

        Console.WriteLine($"\nEmployee: {employee.Name}");

        foreach (var employeeProject in employee.Projects)
        {
            Console.WriteLine($"Project: {employeeProject.Name}");
        }
    }
}
