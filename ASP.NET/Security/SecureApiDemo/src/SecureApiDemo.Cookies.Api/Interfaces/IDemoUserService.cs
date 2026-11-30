using SecureApiDemo.Cookies.Api.Models;

namespace SecureApiDemo.Cookies.Api.Interfaces;

public interface IDemoUserService
{
    public DemoUser? VerifyCredentials(string username, string password);
}
