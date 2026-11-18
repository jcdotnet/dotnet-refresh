using EFCore.Relationships.Data;
using EFCore.Relationships.Demos;
using Microsoft.EntityFrameworkCore;

var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseSqlite("Data Source=relationships.db").Options;  

using var dbContext = new ApplicationDbContext(dbContextOptions);

dbContext.Database.EnsureCreated(); // the DB file is created in the app working directory

// One-to-many relationship
// A department has MANY employees, and a employee belongs to ONE department
Console.WriteLine("One-to-many relationship");
OneToManyDemo.RunDemo(dbContext);

// One-to-one relationship
// A employee can have ONE profile, and a profile belongs to ONE employee
Console.WriteLine("\nOne-to-one relationship");
OneToOneDemo.RunDemo(dbContext);

// Many-to-many relationship
// A employee can develop  MANY projects, and a project can be developed by MANY employees
Console.WriteLine("\nMany-to-many relationship");
ManyToManyDemo.RunDemo(dbContext);

Console.WriteLine("\nLoading demos");
LoadingDemo.RunDemo();

Console.WriteLine("\nThe N+1 Query Problem");
NPlusOneDemo.RunDemo();

