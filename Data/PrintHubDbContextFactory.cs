using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PrintHub.Api.Data;

public sealed class PrintHubDbContextFactory
    : IDesignTimeDbContextFactory<PrintHubDbContext>
{
    public PrintHubDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__PrintHub") ??
            "Host=localhost;Database=PrintHub;Username=postgres;Password=design-time-only";

        DbContextOptions<PrintHubDbContext> options =
            new DbContextOptionsBuilder<PrintHubDbContext>()
                .UseNpgsql(connectionString)
                .Options;

        return new PrintHubDbContext(options);
    }
}
