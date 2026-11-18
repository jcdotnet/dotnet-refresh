namespace EFCore.Relationships.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Many-to-one relationship: FK referencing the Department
    public int DepartmentId { get; set; }

    // Many-to-one relationship: reference navigation property to access the department
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual Department Department { get; set; } = null!;

    // Optional one-to-one relationship with EmployeeProfile: reference navigation property
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual EmployeeProfile? Profile { get; set; }

    // Many-to-many relationship with Project: collction navigation property
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual ICollection<Project> Projects { get; set; } = [];
}