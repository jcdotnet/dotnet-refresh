namespace EFCore.Relationships.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // One-to-many relationship with employees: collection navigation property
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual ICollection<Employee> Employees { get; set; } = [];
}