using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Data;
using PrintHub.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.DataProtection;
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
// ASP.NET CORE IDENTITY
// =====================================================

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>(
        options =>
        {
            // Password requirements
            options.Password.RequiredLength = 12;

            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // Account security
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);

            options.Lockout.MaxFailedAccessAttempts = 5;

            options.User.RequireUniqueEmail = true;
        })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<PrintHubDbContext>();

// =====================================================
// HEALTH CHECKS
// =====================================================

builder.Services.AddHealthChecks();
builder.Services.AddScoped<BusinessProvisioningService>();
builder.Services.AddScoped<RoleInitializationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleInitializer =
        scope.ServiceProvider
            .GetRequiredService<RoleInitializationService>();

    await roleInitializer.InitializeAsync();
}
// =====================================================
// SECURITY MIDDLEWARE
// =====================================================

app.UseAuthentication();

app.UseAuthorization();

// =====================================================
// API ENDPOINTS
// =====================================================

app.MapControllers();

// Development-only Identity endpoints.
// Do not expose unrestricted employee registration.
if (app.Environment.IsDevelopment())
{
    app.MapIdentityApi<ApplicationUser>();
}

app.MapHealthChecks("/health");

app.Run();