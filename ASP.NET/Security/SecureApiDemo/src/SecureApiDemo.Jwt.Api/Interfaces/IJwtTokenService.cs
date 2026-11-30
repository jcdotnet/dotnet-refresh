using SecureApiDemo.Jwt.Api.Dtos;
using SecureApiDemo.Jwt.Api.Models;

namespace SecureApiDemo.Jwt.Api.Interfaces;

public interface IJwtTokenService
{
    public TokenResult GenerateToken(DemoUser user);
}
