using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PrintHub.Api.Services;

public sealed record BusinessTenant(
    Guid BusinessId,
    string Subject,
    string? OrganizationId,
    bool CanManageSettings);

public static class BusinessTenantResolver
{
    public static BusinessTenant? Resolve(ClaimsPrincipal principal)
    {
        string? subject = principal.FindFirstValue("sub") ??
                          principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(subject))
        {
            return null;
        }

        string? organizationId = FindClaim(
            principal,
            "organization_id",
            "organizationId",
            "org_id",
            "activeOrganizationId");

        string tenantKey = organizationId ?? subject;
        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes("PrintHub.Business:" + tenantKey));
        Guid businessId = new(hash.AsSpan(0, 16));

        string? role = FindClaim(
            principal,
            "organization_role",
            "organizationRole",
            "orgRole",
            "org_role",
            "role");
        role ??= principal.FindFirstValue(ClaimTypes.Role);

        bool canManageSettings = organizationId == null ||
            string.Equals(role, "owner", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "administrator", StringComparison.OrdinalIgnoreCase);

        return new BusinessTenant(
            businessId,
            subject,
            organizationId,
            canManageSettings);
    }

    private static string? FindClaim(
        ClaimsPrincipal principal,
        params string[] claimTypes)
    {
        foreach (string claimType in claimTypes)
        {
            string? value = principal.FindFirstValue(claimType);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }
}
