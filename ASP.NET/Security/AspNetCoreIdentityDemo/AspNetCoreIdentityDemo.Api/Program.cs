using AspNetCoreIdentityDemo.Api.Data;
using AspNetCoreIdentityDemo.Api.Models;
using AspNetCoreIdentityDemo.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    // Configure the SQLite DB connection using IdentityDemo.db
    // EF Core will create the file when running the migrations
    options.UseSqlite("Data Source=Data/IdentityDemo.db");
});

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddHostedService<IdentityInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Authentication schemes are configured by AddIdentityApiEndpoints<ApplicationUser>()
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Expose Identity endpoints under /auth 
app.MapGroup("/auth")
    .WithTags("Auth") // Add Auth tag to OpenAPI documentation.
    .MapIdentityApi<ApplicationUser>();

app.Run();
