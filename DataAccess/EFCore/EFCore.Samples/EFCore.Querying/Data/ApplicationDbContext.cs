using EFCore.Querying.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Querying.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    protected ApplicationDbContext()
    {
    }
}