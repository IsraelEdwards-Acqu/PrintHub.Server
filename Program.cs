using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PrintHub.Api.Data;
using PrintHub.Api.Services;
using ScottBrady.IdentityModel.Crypto;
using ScottBrady.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);

var dataProtection = builder.Services
    .AddDataProtection()
    .SetApplicationName("PrintHub.Api");

string? dataProtectionKeyDirectory =
    builder.Configuration["DataProtection:KeyDirectory"];

if (!string.IsNullOrWhiteSpace(dataProtectionKeyDirectory))
{
    Directory.CreateDirectory(dataProtectionKeyDirectory);
    dataProtection.PersistKeysToFileSystem(
        new DirectoryInfo(dataProtectionKeyDirectory));
}

// =====================================================
// CONTROLLERS
// =====================================================

builder.Services.AddControllers(options =>
{
    options.Filters.Add(
        new AuthorizeFilter());
});

// =====================================================
// NEON POSTGRESQL DATABASE
// =====================================================

string connectionString =
    builder.Configuration.GetConnectionString("PrintHub")
    ?? throw new InvalidOperationException(
        "PrintHub database connection is missing.");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "PrintHub database connection is empty.");
}

builder.Services.AddDbContext<PrintHubDbContext>(
    options =>
        options.UseNpgsql(connectionString));

// =====================================================
// NEON AUTH TOKEN VALIDATION
// =====================================================

string neonAuthIssuer = builder.Configuration["NeonAuth:Issuer"]
    ?? throw new InvalidOperationException("Neon Auth issuer is missing.");
string neonAuthAudience = builder.Configuration["NeonAuth:Audience"]
    ?? throw new InvalidOperationException("Neon Auth API audience is missing.");
string neonAuthJwksUrl = builder.Configuration["NeonAuth:JwksUrl"]
    ?? throw new InvalidOperationException("Neon Auth JWKS URL is missing.");

using var authMetadataClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(15)
};
List<SecurityKey> neonSigningKeys = [];
string? jwksLoadFailure = null;

for (int attempt = 1; attempt <= 5 && neonSigningKeys.Count == 0; attempt++)
{
    try
    {
        using HttpResponseMessage jwksResponse =
            await authMetadataClient.GetAsync(neonAuthJwksUrl);
        string jwksJson = await jwksResponse.Content.ReadAsStringAsync();
        if (!jwksResponse.IsSuccessStatusCode)
        {
            jwksLoadFailure =
                $"JWKS endpoint returned HTTP {(int)jwksResponse.StatusCode}.";
        }
        else
        {
            // Read the public signing keys supplied by Neon Auth.
            JsonWebKeySet jwks = new(jwksJson);

            // Convert supported Ed25519 keys into
            // security keys usable by JWT validation.
            neonSigningKeys = jwks.Keys
                .Where(key =>
                    key.Kty == "OKP" &&
                    key.Crv == "Ed25519" &&
                    key.Alg == "EdDSA" &&
                    !string.IsNullOrWhiteSpace(key.X) &&
                    !string.IsNullOrWhiteSpace(key.Kid))
                .Select(key =>
                {
                    byte[] publicKeyBytes =
                        Base64UrlEncoder.DecodeBytes(key.X);

                    if (publicKeyBytes.Length != 32)
                    {
                        throw new InvalidOperationException(
                            "Invalid Ed25519 public key length.");
                    }

                    var parameters = new EdDsaParameters(
                        ExtendedSecurityAlgorithms.Curves.Ed25519)
                    {
                        X = publicKeyBytes
                    };

                    var edDsa = EdDsa.Create(parameters);

                    SecurityKey securityKey =
                        new EdDsaSecurityKey(edDsa)
                        {
                            KeyId = key.Kid
                        };

                    return securityKey;
                })
                .ToList();
            if (neonSigningKeys.Count == 0)
            {
                string keyTypes = string.Join(
                    ", ",
                    jwks.Keys.Select(key => $"{key.Kty}/{key.Alg ?? "algorithm unspecified"}"));
                jwksLoadFailure =
                    $"JWKS endpoint returned {jwks.Keys.Count} key record(s) ({keyTypes}), but none were usable for signature validation.";
            }
        }
    }
    catch (Exception ex) when (
        ex is HttpRequestException or
        System.Text.Json.JsonException or
        TaskCanceledException or
        InvalidOperationException)
    {
        jwksLoadFailure = ex.Message;
    }

    if (neonSigningKeys.Count == 0 && attempt < 5)
    {
        await Task.Delay(TimeSpan.FromSeconds(attempt * 2));
    }
}

if (neonSigningKeys.Count == 0)
{
    string diagnosticUrl = Uri.TryCreate(neonAuthJwksUrl, UriKind.Absolute, out Uri? parsedJwksUrl)
        ? parsedJwksUrl.GetLeftPart(UriPartial.Path)
        : "configured NeonAuth:JwksUrl";
    throw new InvalidOperationException(
        $"Unable to load usable Neon Auth signing keys from {diagnosticUrl} after 5 attempts. " +
        "Check Render's NeonAuth__JwksUrl override and confirm it returns a non-empty JWKS. " +
        $"Last response: {jwksLoadFailure ?? "no key data"}");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = neonAuthIssuer,
            ValidateAudience = true,
            ValidAudience = neonAuthAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = neonSigningKeys,
            ValidAlgorithms = new[] { "EdDSA" },
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),
            NameClaimType = "email",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

// =====================================================
// HEALTH CHECKS
// =====================================================

builder.Services.AddHealthChecks();

var app = builder.Build();
// =====================================================
// SECURITY MIDDLEWARE
// =====================================================

app.UseAuthentication();

app.UseAuthorization();

// =====================================================
// API ENDPOINTS
// =====================================================

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();