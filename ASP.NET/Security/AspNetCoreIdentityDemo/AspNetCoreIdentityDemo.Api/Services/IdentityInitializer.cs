using AspNetCoreIdentityDemo.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AspNetCoreIdentityDemo.Api.Services;

/// <summary>
/// Creates the initial admin user and assigns the Admin role when the application starts
/// Uses IHostedService because a HTTP request is not required to create the admin user..
/// </summary>
public class IdentityInitializer(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // ASP.NET Core Identity services are scoped (while this one is singleton)
        using var scope = scopeFactory.CreateScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Create role
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            var result = await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to create the Admin role");

        }

        // Create admin user
        var email = configuration["InitialAdmin:Email"];
        var password = configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Initial admin credentials are missing");
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(user, "Admin");

            if (!roleResult.Succeeded) throw new InvalidOperationException("Couldn't add Admin role");
        }

    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
