using AspNetCoreIdentityDemo.Api.Dtos;
using AspNetCoreIdentityDemo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreIdentityDemo.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminController(UserManager<ApplicationUser> userManager) : ControllerBase
{

    [HttpGet("hello")]
    public IActionResult HelloAdmin()
    {
        return Ok("Hello, Admin!");
    }

    [HttpGet("users/search")]
    public async Task<IActionResult> GetUser([FromQuery] string email)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user == null) return NotFound();

        return Ok(new UserResponse(user.Id, user.Email!));
    }
}
