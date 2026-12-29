using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrintHub.Api.Models;

namespace PrintHub.Api.Data;

public class PrintHubDbContext
    : IdentityDbContext<
        ApplicationUser,
        IdentityRole<Guid>,
        Guid>
{
    public PrintHubDbContext(
        DbContextOptions<PrintHubDbContext> options)
        : base(options)
    {
    }

    // Existing business records.
    public DbSet<Business> Businesses =>
        Set<Business>();

    // Existing customer communication records.
    public DbSet<CustomerMessage> CustomerMessages =>
        Set<CustomerMessage>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BUSINESS CONFIGURATION

        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(x => x.BusinessId);

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();
        });

        // CUSTOMER MESSAGE CONFIGURATION

        modelBuilder.Entity<CustomerMessage>(entity =>
        {
            entity.HasKey(x => x.MessageId);

            entity.Property(x => x.JobId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Channel)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.BusinessId,
                x.JobId
            });
        });

        // EMPLOYEE CONFIGURATION

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FullName)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => x.BusinessId);
        });
    }
}