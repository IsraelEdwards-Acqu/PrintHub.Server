using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PrintHub.Api.Data;
using PrintHub.Api.Services;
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

using var authMetadataClient = new HttpClient();
string jwksJson = await authMetadataClient.GetStringAsync(neonAuthJwksUrl);
IEnumerable<SecurityKey> neonSigningKeys =
    new JsonWebKeySet(jwksJson).GetSigningKeys();

if (!neonSigningKeys.Any())
{
    throw new InvalidOperationException("Neon Auth returned no signing keys.");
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