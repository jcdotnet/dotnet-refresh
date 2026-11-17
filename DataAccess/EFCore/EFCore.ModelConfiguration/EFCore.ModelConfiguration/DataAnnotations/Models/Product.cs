using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EFCore.ModelConfiguration.DataAnnotations.Models;

public class Product
{
    // As seen in the prev exercise, EF Core identifies Id as the primary key by convention
    // Therefore, the Key attribute is not necessary here, but is included for demo purposes
    [Key]
    public int Id { get; set; }

    [MaxLength(20)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string? Description { get; set; }

    [Precision(10, 2)]
    public decimal Price { get; set; }
    
    public int Stock { get; set; }
}
