using EFCore.Relationships.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EFCore.Relationships.Demos;

public class LoadingDemo
{
    public static void RunDemo()
    {
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=relationships.db")
            .LogTo(Console.WriteLine, LogLevel.Information).Options;

        using var dbContext = new ApplicationDbContext(dbContextOptions);

        Console.WriteLine("Eager loading");
        EagerLoadingDemo(dbContext);

        Console.WriteLine("Explicit loading");
        ExplicitLoadingDemo(dbContext);

        Console.WriteLine("Lazy loading");
        LazyLoadingDemo();
    }

    public static void EagerLoadingDemo(ApplicationDbContext dbContext)
    {
        dbContext.ChangeTracker.Clear();

        // Include() and ThenInclude() load related entities as part of the initial query.
        // EF Core uses JOINs to retrieve the department, employees and projects in a single SQL query
        var department = dbContext.Departments
            .Include(d => d.Employees).ThenInclude(e => e.Projects)
            .First(d => d.Name == "Engineering");

        Console.WriteLine($"Department: {department.Name}");

        foreach (var employee in department.Employees)
        {
            Console.WriteLine($"\nEmployee: {employee.Name}");

            foreach (var project in employee.Projects)
            {
                Console.WriteLine($"Project: {project.Name}");
            }
        }
    }

    public static void ExplicitLoadingDemo(ApplicationDbContext dbContext)
    {
        dbContext.ChangeTracker.Clear();

        // First loading the initial entities (departments) 
        var department = dbContext.Departments.First(d => d.Name == "Engineering");

        Console.WriteLine($"Department: {department.Name}");

        var employees = dbContext.Entry(department).Collection(d => d.Employees);

        Console.WriteLine($"Employees loaded: {employees.IsLoaded}"); // False (employees not loaded yet)

        // Explicitly loading the related employees (Load executes a separate uery to retrieve them)
        employees.Load();

        Console.WriteLine($"Employees loaded: {employees.IsLoaded}"); // True

        foreach (var employee in department.Employees)
        {
            Console.WriteLine($"Employee: {employee.Name}");
        }
    }

    private static void LazyLoadingDemo()
    {
        // https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite("Data Source=relationships.db")
            .LogTo(Console.WriteLine, LogLevel.Information).Options;

        using var dbContext = new ApplicationDbContext(dbContextOptions);

        var employee = dbContext.Employees.First(e => e.Name == "John Doe");

        Console.WriteLine($"Employee: {employee.Name}");

        // Accessing the navigation property triggers a separate database query (lazy loading)
        Console.WriteLine($"Department: {employee.Department.Name}");
    }

}
