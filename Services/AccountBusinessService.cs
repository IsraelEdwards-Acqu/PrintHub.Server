using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Data;
using PrintHub.Api.Models;

namespace PrintHub.Api.Services;

public sealed class AccountBusinessService
{
    private readonly PrintHubDbContext _database;

    public AccountBusinessService(PrintHubDbContext database)
    {
        _database = database;
    }

    public async Task<Business?> GetForAccountAsync(
        BusinessTenant tenant,
        CancellationToken cancellationToken)
    {
        Business? business = await _database.Businesses.SingleOrDefaultAsync(
            candidate => candidate.OwnerSubject == tenant.Subject,
            cancellationToken);
        if (business != null)
        {
            return business;
        }

        business = await _database.Businesses.SingleOrDefaultAsync(
            candidate => candidate.BusinessId == tenant.BusinessId,
            cancellationToken);
        if (business != null)
        {
            return await ClaimIfUnownedAsync(business, tenant, cancellationToken);
        }

        // Legacy organization records did not store the organization ID. Their
        // pricing creator is the safest available account association.
        List<Guid> legacyBusinessIds = await _database.BusinessPricingRules
            .Where(rule => rule.CreatedBySubject == tenant.Subject)
            .Select(rule => rule.BusinessId)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (legacyBusinessIds.Count == 1)
        {
            business = await _database.Businesses.SingleOrDefaultAsync(
                candidate => candidate.BusinessId == legacyBusinessIds[0],
                cancellationToken);
            if (business != null)
            {
                return await ClaimIfUnownedAsync(business, tenant, cancellationToken);
            }
        }

        return null;
    }

    public async Task<Business> CreateForAccountAsync(
        BusinessTenant tenant,
        BusinessProfileRequest request,
        CancellationToken cancellationToken)
    {
        Business business = new()
        {
            BusinessId = tenant.BusinessId,
            OwnerSubject = tenant.Subject,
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
        return business;
    }

    private async Task<Business?> ClaimIfUnownedAsync(
        Business business,
        BusinessTenant tenant,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(business.OwnerSubject) &&
            business.OwnerSubject != tenant.Subject)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(business.OwnerSubject))
        {
            business.OwnerSubject = tenant.Subject;
            await _database.SaveChangesAsync(cancellationToken);
        }

        return business;
    }
}
