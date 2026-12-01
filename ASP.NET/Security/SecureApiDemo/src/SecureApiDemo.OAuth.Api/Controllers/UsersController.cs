using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureApiDemo.OAuth.Api.Dtos;
using System.Security.Claims;

namespace SecureApiDemo.OAuth.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult GetPublic()
    {
        return Ok("This is a public endpoint. No authentication required.");
    }

    [Authorize]
    [HttpGet("message")]
    public IActionResult GetProtectedMessage()
    {
        return Ok("Hello! You are authenticated and can access this protected resource.");
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        // Retrieve the unique identifier and username from the claims provided by Keycloak
        var userId = User.FindFirstValue("sub");
        var username = User.FindFirstValue("preferred_username");

        if (userId == null || username == null)
            return Unauthorized();

        return Ok(new UserResponse(userId, username));
    }

}
