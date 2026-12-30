using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Constants;
using PrintHub.Api.Data;
using PrintHub.Api.Models;
using System.ComponentModel.DataAnnotations;
namespace PrintHub.Api.Services;

public class BusinessProvisioningService
{
    private readonly PrintHubDbContext _database;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public BusinessProvisioningService(
        PrintHubDbContext database,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _database = database;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<Guid> CreateBusinessWithOwnerAsync(
        string businessName,
        string ownerName,
        string ownerEmail,
        string password,
        string? businessPhone = null,
        string? businessAddress = null,
        string country = "Ghana",
        string currencyCode = "GHS")
    {
        if (string.IsNullOrWhiteSpace(businessName) ||
            string.IsNullOrWhiteSpace(ownerName) ||
            string.IsNullOrWhiteSpace(ownerEmail) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException(
                "All business registration fields are required.");
        }

        businessName = businessName.Trim();
        ownerName = ownerName.Trim();
        ownerEmail = ownerEmail.Trim();
        country = country.Trim();
        currencyCode = currencyCode.Trim().ToUpperInvariant();

        if (businessName.Length > 200 || ownerName.Length > 200 ||
            ownerEmail.Length > 256 ||
            (businessPhone?.Length ?? 0) > 30 ||
            (businessAddress?.Length ?? 0) > 200 ||
            country.Length is 0 or > 100 ||
            currencyCode.Length != 3 ||
            !currencyCode.All(char.IsAsciiLetter))
        {
            throw new ArgumentException(
                "One or more business or owner fields exceed their allowed format or length.");
        }

        if (await _userManager.FindByEmailAsync(ownerEmail) != null)
        {
            throw new InvalidOperationException(
                "An account already exists with this email.");
        }

        if (!await _roleManager.RoleExistsAsync(EmployeeRoles.Owner))
        {
            IdentityResult roleResult =
                await _roleManager.CreateAsync(
                    new IdentityRole<Guid>(EmployeeRoles.Owner));

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        Business business = new()
        {
            BusinessId = Guid.NewGuid(),
            Name = businessName,
            Email = ownerEmail,
            PhoneNumber = businessPhone?.Trim() ?? string.Empty,
            Address = businessAddress?.Trim() ?? string.Empty,
            Country = country,
            CurrencyCode = currencyCode,
            IsActive = false,
            IsVerified = false
        };

        ApplicationUser owner = new()
        {
            Id = Guid.NewGuid(),
            BusinessId = business.BusinessId,
            FullName = ownerName,
            UserName = ownerEmail,
            Email = ownerEmail,
            EmailConfirmed = false,
            IsActive = false
        };

        await using var transaction =
            await _database.Database.BeginTransactionAsync();

        try
        {
            _database.Businesses.Add(business);
            await _database.SaveChangesAsync();

            IdentityResult userResult =
                await _userManager.CreateAsync(owner, password);

            if (!userResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        userResult.Errors.Select(e => e.Description)));
            }

            IdentityResult assignmentResult =
                await _userManager.AddToRoleAsync(
                    owner,
                    EmployeeRoles.Owner);

            if (!assignmentResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        assignmentResult.Errors.Select(e => e.Description)));
            }

            await transaction.CommitAsync();

            return business.BusinessId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}