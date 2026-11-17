using Microsoft.EntityFrameworkCore;

using Conventions = EFCore.ModelConfiguration.Conventions;
using DataAnnotations = EFCore.ModelConfiguration.DataAnnotations;
using FluentApi = EFCore.ModelConfiguration.FluentApi;

// Conventions: Inspecting the model configuration applied automatically by EF Core
Console.WriteLine("Conventions");
{
    var dbContextOptions = new DbContextOptionsBuilder<Conventions.ApplicationDbContext>()
    .UseSqlite("Data Source=products.db")
    .Options;

    using var dbContext = new Conventions.ApplicationDbContext(dbContextOptions);

    InspectEntity(dbContext, typeof(Conventions.Models.Product));
}

// Data Annotations: Inspect how the attributes affect the EF Core model
Console.WriteLine("Data Annotations");
{
    var dbContextOptions = new DbContextOptionsBuilder<DataAnnotations.ApplicationDbContext>()
    .UseSqlite("Data Source=products.db")
    .Options;

    using var dbContext = new DataAnnotations.ApplicationDbContext(dbContextOptions);

    InspectEntity(dbContext, typeof(DataAnnotations.Models.Product));
}

// Fluent API: Inspect how fluent API affects the EF Core model
Console.WriteLine("Fluent API");
{
    var dbContextOptions = new DbContextOptionsBuilder<FluentApi.ApplicationDbContext>()
    .UseSqlite("Data Source=products.db")
    .Options;

    using var dbContext = new FluentApi.ApplicationDbContext(dbContextOptions);

    InspectEntity(dbContext, typeof(FluentApi.Models.Product));
}


static void InspectEntity(DbContext dbContext, Type entityType)
{
    var entityMetadata = dbContext.Model.FindEntityType(entityType);

    if (entityMetadata is null)
    {
        Console.WriteLine($"Entity {entityType.Name} not found.");
        return;
    }

    // Default conventions for primary key
    var primaryKey = entityMetadata.FindPrimaryKey();

    Console.WriteLine($"Primary key: {primaryKey?.Properties[0].Name}");
    Console.WriteLine($"TableName = {entityMetadata.GetTableName()}");

    // Properties and table column info
    foreach (var property in entityMetadata.GetProperties())
    {
        Console.WriteLine(property.Name);
        Console.WriteLine($"IsNullable = {property.IsNullable}");
        Console.WriteLine($"ColumnName = {property.GetColumnName()}");
        Console.WriteLine($"ColumnType = {property.GetColumnType()}");
        Console.WriteLine($"MaxLength = {property.GetMaxLength()?.ToString() ?? "Not configured"}");
    }
}