using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController : ControllerBase
{
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        string? subject = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(subject))
        {
            return Unauthorized();
        }

        return Ok(new
        {
            Subject = subject,
            Email = User.FindFirst("email")?.Value,
            OrganizationId = User.FindFirst("organization_id")?.Value
                ?? User.FindFirst("organizationId")?.Value
                ?? User.FindFirst("org_id")?.Value,
            Roles = User.FindAll("role").Select(claim => claim.Value).ToArray()
        });
    }
}