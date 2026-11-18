using EFCore.Relationships.Data;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Relationships.Demos;

public class Helper
{
    public static void InspectForeignKeys(ApplicationDbContext dbContext, Type entityType)
    {
        var entityMetadata = dbContext.Model.FindEntityType(entityType);

        if (entityMetadata is null)
        {
            Console.WriteLine($"Entity {entityType.Name} not found.");
            return;
        }

        var foreignKeys = entityMetadata.GetForeignKeys();

        if (!foreignKeys.Any())
        {
            Console.WriteLine("Employee: No Foreign Keys");
            return;
        }

        foreach (var fk in foreignKeys)
        {

            Console.WriteLine("Foreign key overview:");
            Console.WriteLine(fk);

            Console.WriteLine($"Foreign key properties: {string.Join(", ", fk.Properties.Select(p => p.Name))}");

            Console.WriteLine($"Relationship:");
            Console.WriteLine($"Dependent entity: {fk.DeclaringEntityType.Name}");
            Console.WriteLine($"Principal entity: {fk.PrincipalEntityType.Name}");

            Console.WriteLine($"Dependent-to-principal navigation: {fk.DependentToPrincipal?.Name}");
            Console.WriteLine($"Principal-to-dependent navigation: {fk.PrincipalToDependent?.Name}");
        }
    }

    public static void InspectSkipNavigations(ApplicationDbContext dbContext, Type entityType)
    {
        var entityMetadata = dbContext.Model.FindEntityType(entityType);

        if (entityMetadata is null)
        {
            Console.WriteLine($"Entity {entityType.Name} not found.");
            return;
        }

        var skipNavigations = entityMetadata.GetSkipNavigations();

        if (!skipNavigations.Any())
        {
            Console.WriteLine($"{entityType.Name}: No skip navigations found.");
            return;
        }

        foreach (var navigation in skipNavigations)
        {
            Console.WriteLine($"Navigation: {navigation.Name}");
            Console.WriteLine($"Target entity: {navigation.TargetEntityType.Name}");
            Console.WriteLine($"Join entity: {navigation.JoinEntityType.Name}");
            Console.WriteLine($"Join table: {navigation.JoinEntityType.GetTableName()}");
            Console.WriteLine($"Inverse navigation: {navigation.Inverse?.Name}");
        }
    }
}
