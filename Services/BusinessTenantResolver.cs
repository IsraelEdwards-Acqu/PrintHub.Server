using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PrintHub.Api.Services;

public sealed record BusinessTenant(
    Guid BusinessId,
    string Subject);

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

        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes("PrintHub.Business:" + subject));
        Guid businessId = new(hash.AsSpan(0, 16));
        return new BusinessTenant(businessId, subject);
    }
}
