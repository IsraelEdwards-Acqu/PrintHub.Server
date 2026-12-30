using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrintHub.Api.Models;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;

    public AccountController(
        UserManager<ApplicationUser> users)
    {
        _users = users;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        ApplicationUser? user =
            await _users.GetUserAsync(User);

        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        IList<string> roles =
            await _users.GetRolesAsync(user);

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            user.BusinessId,
            Roles = roles
        });
    }
}