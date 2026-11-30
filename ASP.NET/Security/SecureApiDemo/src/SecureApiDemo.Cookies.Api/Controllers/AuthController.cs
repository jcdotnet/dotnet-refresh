using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SecureApiDemo.Cookies.Api.Dtos;
using SecureApiDemo.Cookies.Api.Interfaces;
using System.Security.Claims;

namespace SecureApiDemo.Cookies.Api.Controllers;

[Route("api/[controller]")]
[ApiController()]
public class AuthController(IDemoUserService service) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        // Validate the supplied credentials
        var user = service.VerifyCredentials(loginRequest.Username, loginRequest.Password);

        if (user == null) return Unauthorized();

        // Create the authenticated user's identity using claims
        var nameIdentifier = new Claim(ClaimTypes.NameIdentifier, user.Id.ToString());
        var userName = new Claim(ClaimTypes.Name, user.Username);

        var claimsIdentity = new ClaimsIdentity( [nameIdentifier, userName],
            CookieAuthenticationDefaults.AuthenticationScheme);

        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        // Sign in using the cookie authentication scheme
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            claimsPrincipal);

        return Ok(user);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        // Sign out using the cookie authentication scheme, expiring the authentication cookie
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok();
    }
}
