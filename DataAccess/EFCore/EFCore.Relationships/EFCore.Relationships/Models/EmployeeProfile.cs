namespace EFCore.Relationships.Models;

public class EmployeeProfile
{
    public int Id { get; set; }
    public string Biography { get; set; } = string.Empty;

    // One-to-one relationship: FK referencing the principal entity (Employee)
    public int EmployeeId { get; set; }

    // One-to-one relationship with the principal entity (Employee): reference navigation property
    // Added virtual in Step 3 (Lazy Loading) to enable EF Core lazy-loading proxies.
    public virtual Employee Employee { get; set; } = null!;
}