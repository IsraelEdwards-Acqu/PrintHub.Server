using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Constants;
using PrintHub.Api.Data;
using PrintHub.Api.Models;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/business/profile")]
[Authorize]
public sealed class BusinessProfileController : ControllerBase
{
    private readonly PrintHubDbContext _database;
    private readonly UserManager<ApplicationUser> _users;

    public BusinessProfileController(
        PrintHubDbContext database,
        UserManager<ApplicationUser> users)
    {
        _database = database;
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<BusinessProfileResponse>> GetProfileAsync(
        CancellationToken cancellationToken)
    {
        Business? business = await GetCurrentBusinessAsync(cancellationToken);
        if (business == null)
        {
            return Unauthorized();
        }

        return Ok(ToResponse(business));
    }

    [HttpPut]
    [Authorize(Roles = EmployeeRoles.Owner + "," + EmployeeRoles.Administrator)]
    public async Task<ActionResult<BusinessProfileResponse>> UpdateProfileAsync(
        BusinessProfileRequest request,
        CancellationToken cancellationToken)
    {
        Business? business = await GetCurrentBusinessAsync(cancellationToken);
        if (business == null)
        {
            return Unauthorized();
        }

        business.Name = request.Name.Trim();
        business.Email = request.Email.Trim();
        business.PhoneNumber = request.PhoneNumber.Trim();
        business.Address = request.Address.Trim();
        business.Country = request.Country.Trim();
        business.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();

        await _database.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(business));
    }

    private async Task<Business?> GetCurrentBusinessAsync(
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await _users.GetUserAsync(User);
        if (user == null ||
            !user.IsActive ||
            !user.EmailConfirmed ||
            user.BusinessId == Guid.Empty)
        {
            return null;
        }

        Business? business = await _database.Businesses
            .SingleOrDefaultAsync(
                candidate => candidate.BusinessId == user.BusinessId,
                cancellationToken);

        return business is { IsActive: true, IsVerified: true }
            ? business
            : null;
    }

    private static BusinessProfileResponse ToResponse(Business business)
    {
        return new BusinessProfileResponse
        {
            BusinessId = business.BusinessId,
            Name = business.Name,
            Email = business.Email,
            PhoneNumber = business.PhoneNumber,
            Address = business.Address,
            Country = business.Country,
            CurrencyCode = business.CurrencyCode
        };
    }
}
