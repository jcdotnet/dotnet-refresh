using AspNetCoreIdentityDemo.Api.Dtos;
using AspNetCoreIdentityDemo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AspNetCoreIdentityDemo.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController(UserManager<ApplicationUser> userManager) : ControllerBase
{
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        
        var user = await userManager.GetUserAsync(User);
        if (user == null || string.IsNullOrWhiteSpace(user.Email))
            return Unauthorized();

        var roles = await userManager.GetRolesAsync(user);

        return Ok(new CurrentUserResponse(user.Id, user.Email, roles));
    }

    [Authorize]
    [HttpGet("me/claims")]
    public IActionResult GetCurrentUserFromClaims()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(email))
            return Unauthorized();

        return Ok(new UserResponse(userId, email));
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user == null) return NotFound();

        return Ok(new UserResponse(user.Id, user.Email!));
    }


    [Authorize]
    [HttpGet("search")]
    public async Task<IActionResult> GetUser([FromQuery] string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null) return NotFound();

        return Ok(new UserResponse(user.Id, user.Email!));
    }
}
