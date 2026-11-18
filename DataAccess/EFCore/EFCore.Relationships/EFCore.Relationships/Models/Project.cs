namespace EFCore.Relationships.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Many-to-many relationship with Eeployee: collction navigation property
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual ICollection<Employee> Employees { get; set; } = [];
}