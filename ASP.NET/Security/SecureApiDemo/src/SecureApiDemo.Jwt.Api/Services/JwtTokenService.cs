using Microsoft.IdentityModel.Tokens;
using SecureApiDemo.Jwt.Api.Dtos;
using SecureApiDemo.Jwt.Api.Interfaces;
using SecureApiDemo.Jwt.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecureApiDemo.Jwt.Api.Services;

public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    private readonly string _secretKey = configuration["Jwt:SecretKey"]
        ?? throw new InvalidOperationException("JWT secret key is not configured.");

    public TokenResult GenerateToken(DemoUser user)
    {
        // Create the JWT claims for the authenticated user
        var nameIdentifier = new Claim(ClaimTypes.NameIdentifier, user.Id.ToString());
        var userName = new Claim(ClaimTypes.Name, user.Username);

        // Token signing credentials
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // Create the JWT
        var token = new JwtSecurityToken(
            issuer: "SecureApiDemo.Jwt.Api",
            audience: "SecureApiDemo.Jwt.Client",
            claims: [nameIdentifier, userName],
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        // Serialize the JWT
        var handler = new JwtSecurityTokenHandler();
        string tokenString = handler.WriteToken(token);

        return new TokenResult(tokenString, token.ValidTo);
    }
}
