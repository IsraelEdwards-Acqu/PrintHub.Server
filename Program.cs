using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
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
// NEON AUTH SESSION VALIDATION
// =====================================================

string neonAuthBaseAddress = builder.Configuration["NeonAuth:BaseAddress"]
    ?? throw new InvalidOperationException("Neon Auth base address is missing.");

builder.Services.AddHttpClient("NeonAuth", client =>
{
    client.BaseAddress = new Uri(neonAuthBaseAddress, UriKind.Absolute);
    client.Timeout = TimeSpan.FromSeconds(20);
});

builder.Services
    .AddAuthentication(NeonSessionAuthenticationDefaults.Scheme)
    .AddScheme<AuthenticationSchemeOptions, NeonSessionAuthenticationHandler>(
        NeonSessionAuthenticationDefaults.Scheme,
        options => { });

builder.Services.AddAuthorization();

// =====================================================
// HEALTH CHECKS
// =====================================================

builder.Services.AddHealthChecks();

var app = builder.Build();

await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
{
    PrintHubDbContext database = scope.ServiceProvider.GetRequiredService<PrintHubDbContext>();
    ILogger<Program> logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    string[] pendingMigrations = (await database.Database.GetPendingMigrationsAsync()).ToArray();
    logger.LogInformation(
        "Applying {MigrationCount} pending database migration(s): {Migrations}",
        pendingMigrations.Length,
        string.Join(", ", pendingMigrations));
    await database.Database.MigrateAsync();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            message = "The PrintHub API could not complete the request. Check the Render logs for the server error."
        });
    });
});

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