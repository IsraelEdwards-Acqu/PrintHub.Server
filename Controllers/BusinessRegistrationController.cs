using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintHub.Api.Models;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/business-registration")]
public class BusinessRegistrationController : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public IActionResult Register(
        [FromBody] RegisterBusinessRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        return StatusCode(
            StatusCodes.Status503ServiceUnavailable,
            new
            {
                Message =
                    "Business registration is not yet enabled. " +
                    "Verified email onboarding is required."
            });
    }
}