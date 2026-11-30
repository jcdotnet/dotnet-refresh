using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureApiDemo.Cookies.Api.Dtos;
using System.Security.Claims;

namespace SecureApiDemo.Cookies.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{

    [Authorize]
    [HttpGet("message")]
    public IActionResult GetProtectedMessage()
    {
        return Ok("Hello! You are authenticated and can access this protected resource.");
    }

    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var username = User.FindFirstValue(ClaimTypes.Name);
        
        if (userId == null || username == null) return Unauthorized();

        return Ok(new UserResponse(int.Parse(userId), username));
    }
}
