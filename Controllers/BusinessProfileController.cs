using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Data;
using PrintHub.Api.Models;
using PrintHub.Api.Services;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/business/profile")]
[Authorize]
public sealed class BusinessProfileController : ControllerBase
{
    private readonly PrintHubDbContext _database;

    public BusinessProfileController(PrintHubDbContext database)
    {
        _database = database;
    }

    [HttpGet]
    public async Task<ActionResult<BusinessProfileResponse>> GetProfileAsync(
        CancellationToken cancellationToken)
    {
        BusinessTenant? tenant = BusinessTenantResolver.Resolve(User);
        if (tenant == null)
        {
            return Unauthorized();
        }

        Business? business = await _database.Businesses
            .SingleOrDefaultAsync(
                candidate => candidate.BusinessId == tenant.BusinessId,
                cancellationToken);
        if (business == null)
        {
            return NotFound();
        }

        return Ok(ToResponse(business));
    }

    [HttpPost]
    public async Task<ActionResult<BusinessProfileResponse>> CreateProfileAsync(
        BusinessProfileRequest request,
        CancellationToken cancellationToken)
    {
        BusinessTenant? tenant = BusinessTenantResolver.Resolve(User);
        if (tenant == null)
        {
            return Unauthorized();
        }

        if (!tenant.CanManageSettings)
        {
            return Forbid();
        }

        bool exists = await _database.Businesses.AnyAsync(
            candidate => candidate.BusinessId == tenant.BusinessId,
            cancellationToken);
        if (exists)
        {
            return Conflict(new { Message = "This organization already has a business profile." });
        }

        Business business = new()
        {
            BusinessId = tenant.BusinessId,
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Address = request.Address.Trim(),
            Country = request.Country.Trim(),
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
            IsActive = true,
            IsVerified = true,
            VerifiedAtUtc = DateTime.UtcNow
        };

        _database.Businesses.Add(business);
        await _database.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetProfileAsync),
            null,
            ToResponse(business));
    }

    [HttpPut]
    public async Task<ActionResult<BusinessProfileResponse>> UpdateProfileAsync(
        BusinessProfileRequest request,
        CancellationToken cancellationToken)
    {
        BusinessTenant? tenant = BusinessTenantResolver.Resolve(User);
        if (tenant == null)
        {
            return Unauthorized();
        }

        if (!tenant.CanManageSettings)
        {
            return Forbid();
        }

        Business? business = await _database.Businesses
            .SingleOrDefaultAsync(
                candidate => candidate.BusinessId == tenant.BusinessId,
                cancellationToken);
        if (business == null)
        {
            return NotFound();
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
