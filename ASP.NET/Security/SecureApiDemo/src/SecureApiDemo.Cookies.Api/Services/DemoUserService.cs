using Microsoft.AspNetCore.Identity;
using SecureApiDemo.Cookies.Api.Interfaces;
using SecureApiDemo.Cookies.Api.Models;

namespace SecureApiDemo.Cookies.Api.Services;

public class DemoUserService : IDemoUserService
{
    private readonly List<DemoUser> _demoUsers = [];
    private readonly PasswordHasher<DemoUser> _passwordHasher = new();

    public DemoUserService()
    {
        var user = new DemoUser
        {
            Id = 1,
            Username = "demo"
        };
        // PasswordHasher uses PBKDF2 with HMAC-SHA512 to derive the password hash.
        user.PasswordHash = _passwordHasher.HashPassword(user, "123456");

        _demoUsers.Add(user);
    }

    public DemoUser? VerifyCredentials(string username, string password)
    {
        var user = _demoUsers.FirstOrDefault(u => u.Username == username);

        if (user == null) return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        return result != PasswordVerificationResult.Failed ? user : null;
    }
}
