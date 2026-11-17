using EFCore.ModelConfiguration.Conventions.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.ModelConfiguration.Conventions;
public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}
