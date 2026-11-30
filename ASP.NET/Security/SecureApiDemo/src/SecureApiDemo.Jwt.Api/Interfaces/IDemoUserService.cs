using SecureApiDemo.Jwt.Api.Models;

namespace SecureApiDemo.Jwt.Api.Interfaces;

public interface IDemoUserService
{
    public DemoUser? VerifyCredentials(string username, string password);
}
