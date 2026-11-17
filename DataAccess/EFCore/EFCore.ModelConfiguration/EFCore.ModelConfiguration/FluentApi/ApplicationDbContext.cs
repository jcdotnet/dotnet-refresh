using EFCore.ModelConfiguration.FluentApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.ModelConfiguration.FluentApi;

public class ApplicationDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Not needed because EF Core identifies Id as the primary key but included for demo purposes
        modelBuilder.Entity<Product>().HasKey(t => t.Id);

        modelBuilder.Entity<Product>().Property(t => t.Description).IsRequired();
        modelBuilder.Entity<Product>().Property(t => t.Name).HasMaxLength(50);
        modelBuilder.Entity<Product>().Property(t => t.Price).HasPrecision(10, 2);
    }
}
