using EFCore.Relationships.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Relationships.Data;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees {  get; set; }

    public DbSet<EmployeeProfile> EmployeeProfiles { get; set; }

    public DbSet<Project> Projects { get; set; }
}
