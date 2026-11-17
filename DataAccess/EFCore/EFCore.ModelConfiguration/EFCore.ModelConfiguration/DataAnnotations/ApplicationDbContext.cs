using EFCore.ModelConfiguration.DataAnnotations.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.ModelConfiguration.DataAnnotations;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}
