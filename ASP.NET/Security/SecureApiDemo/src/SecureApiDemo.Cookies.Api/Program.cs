using Microsoft.AspNetCore.Authentication.Cookies;
using SecureApiDemo.Cookies.Api.Interfaces;
using SecureApiDemo.Cookies.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure cookie authentication as the default authentication scheme
builder.Services   
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SecureApi.Auth";
        // Prevents client-side JavaScript from accessing the cookie (e.g. document.cookie)
        options.Cookie.HttpOnly = true;
        // Sends the cookie only over HTTPS.
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });
builder.Services.AddAuthorization();

builder.Services.AddSingleton<IDemoUserService, DemoUserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();    // Authenticate the user
app.UseAuthorization();     // Apply authorization rules

app.MapControllers();

app.Run();
