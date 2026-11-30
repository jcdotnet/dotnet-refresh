using Microsoft.AspNetCore.Mvc;
using SecureApiDemo.Jwt.Api.Dtos;
using SecureApiDemo.Jwt.Api.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace SecureApiDemo.Jwt.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IDemoUserService userService, IJwtTokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login(LoginRequest loginRequest)
    {
        // Validate the supplied credentials
        var user = userService.VerifyCredentials(loginRequest.Username, loginRequest.Password);

        if (user == null) return Unauthorized();

        // Generate a signed JWT access token when credentials are valid
        var token = tokenService.GenerateToken(user);       

        return Ok(token);
    }

    // Logout:
    // JWT tokens are stateless and cannot be invalidated by simply logging out
    // The client must discard the token and stop sending it
    // The token remains valid until it expires unless a revocation mechanism is implemented
}
