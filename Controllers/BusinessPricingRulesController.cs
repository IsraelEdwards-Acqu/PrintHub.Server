using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Data;
using PrintHub.Api.Models;
using PrintHub.Api.Services;

namespace PrintHub.Api.Controllers;

[ApiController]
[Route("api/business/pricing-rules")]
[Authorize]
public sealed class BusinessPricingRulesController : ControllerBase
{
    private static readonly HashSet<string> SupportedMethods = new(
        StringComparer.OrdinalIgnoreCase)
    {
        "PerSheet",
        "PerPiece",
        "PerSquareMeter",
        "PerBatch"
    };

    private readonly PrintHubDbContext _database;

    public BusinessPricingRulesController(PrintHubDbContext database)
    {
        _database = database;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BusinessPricingRuleResponse>>> GetRulesAsync(
        [FromQuery] string? productType,
        [FromQuery] string? materialType,
        [FromQuery] string? sizeCode,
        CancellationToken cancellationToken)
    {
        BusinessTenant? tenant = BusinessTenantResolver.Resolve(User);
        if (tenant == null)
        {
            return Unauthorized();
        }

        IQueryable<BusinessPricingRule> query = _database.BusinessPricingRules
            .AsNoTracking()
            .Where(rule => rule.BusinessId == tenant.BusinessId && rule.IsActive);

        if (!string.IsNullOrWhiteSpace(productType))
        {
            query = query.Where(rule => rule.ProductType == productType.Trim());
        }

        if (!string.IsNullOrWhiteSpace(materialType))
        {
            query = query.Where(rule => rule.MaterialType == materialType.Trim());
        }

        if (!string.IsNullOrWhiteSpace(sizeCode))
        {
            query = query.Where(rule => rule.SizeCode == sizeCode.Trim());
        }

        List<BusinessPricingRule> rules = await query
            .OrderBy(rule => rule.ProductType)
            .ThenBy(rule => rule.MaterialType)
            .ThenBy(rule => rule.SizeCode)
            .ToListAsync(cancellationToken);

        return Ok(rules.Select(ToResponse).ToArray());
    }

    [HttpPost]
    public async Task<ActionResult<BusinessPricingRuleResponse>> SaveRuleAsync(
        BusinessPricingRuleRequest request,
        CancellationToken cancellationToken)
    {
        BusinessTenant? tenant = BusinessTenantResolver.Resolve(User);
        if (tenant == null)
        {
            return Unauthorized();
        }

        if (!tenant.CanManageSettings)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new
                {
                    message = "The active Neon organization role is not owner or administrator. Confirm this account's role, then sign in again to refresh its organization token."
                });
        }

        if (!SupportedMethods.Contains(request.PricingMethod))
        {
            return BadRequest(new
            {
                Message = "Use PerSheet, PerPiece, PerSquareMeter, or PerBatch."
            });
        }

        Business? business = await _database.Businesses
            .SingleOrDefaultAsync(
                candidate => candidate.BusinessId == tenant.BusinessId,
                cancellationToken);
        if (business == null)
        {
            return Conflict(new
            {
                Message = "Create the business profile before adding prices."
            });
        }

        string currencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(
                currencyCode,
                business.CurrencyCode,
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                Message = $"Pricing currency must match the business currency ({business.CurrencyCode})."
            });
        }

        string product = request.ProductType.Trim();
        string material = request.MaterialType.Trim();
        string size = request.SizeCode.Trim();
        string method = request.PricingMethod.Trim();

        await using var transaction =
            await _database.Database.BeginTransactionAsync(cancellationToken);

        List<BusinessPricingRule> previousVersions = await _database.BusinessPricingRules
            .Where(rule =>
                rule.BusinessId == tenant.BusinessId &&
                rule.ProductType == product &&
                rule.MaterialType == material &&
                rule.SizeCode == size &&
                rule.PricingMethod == method)
            .ToListAsync(cancellationToken);

        int version = previousVersions.Count == 0
            ? 1
            : previousVersions.Max(rule => rule.Version) + 1;

        foreach (BusinessPricingRule previous in previousVersions.Where(rule => rule.IsActive))
        {
            previous.IsActive = false;
        }

        BusinessPricingRule rule = new()
        {
            BusinessId = tenant.BusinessId,
            ProductType = product,
            MaterialType = material,
            SizeCode = size,
            PricingMethod = method,
            UnitPrice = request.UnitPrice,
            CurrencyCode = currencyCode,
            BatchSize = request.BatchSize,
            MinimumBillableArea = request.MinimumBillableArea,
            AreaRoundingIncrement = request.AreaRoundingIncrement,
            Version = version,
            IsActive = true,
            CreatedBySubject = tenant.Subject,
            CreatedAtUtc = DateTime.UtcNow
        };

        _database.BusinessPricingRules.Add(rule);
        await _database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetRulesAsync),
            new
            {
                productType = product,
                materialType = material,
                sizeCode = size
            },
            ToResponse(rule));
    }

    private static BusinessPricingRuleResponse ToResponse(
        BusinessPricingRule rule)
    {
        return new BusinessPricingRuleResponse
        {
            PricingRuleId = rule.PricingRuleId,
            ProductType = rule.ProductType,
            MaterialType = rule.MaterialType,
            SizeCode = rule.SizeCode,
            PricingMethod = rule.PricingMethod,
            UnitPrice = rule.UnitPrice,
            CurrencyCode = rule.CurrencyCode,
            BatchSize = rule.BatchSize,
            MinimumBillableArea = rule.MinimumBillableArea,
            AreaRoundingIncrement = rule.AreaRoundingIncrement,
            Version = rule.Version,
            IsActive = rule.IsActive,
            CreatedAtUtc = rule.CreatedAtUtc
        };
    }
}
