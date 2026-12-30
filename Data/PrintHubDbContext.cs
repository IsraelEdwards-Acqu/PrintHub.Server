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

    public DbSet<BusinessPricingRule> BusinessPricingRules =>
        Set<BusinessPricingRule>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // BUSINESS CONFIGURATION

        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(x => x.BusinessId);

            entity.Property(x => x.OwnerSubject)
                .HasMaxLength(200);

            entity.HasIndex(x => x.OwnerSubject)
                .IsUnique()
                .HasFilter("\"OwnerSubject\" <> ''");

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();
        });

        modelBuilder.Entity<BusinessPricingRule>(entity =>
        {
            entity.HasKey(x => x.PricingRuleId);

            entity.Property(x => x.ProductType)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(x => x.MaterialType)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(x => x.SizeCode)
                .HasMaxLength(40)
                .IsRequired();
            entity.Property(x => x.PricingMethod)
                .HasMaxLength(30)
                .IsRequired();
            entity.Property(x => x.CurrencyCode)
                .HasMaxLength(3)
                .IsRequired();
            entity.Property(x => x.UnitPrice).HasPrecision(18, 4);
            entity.Property(x => x.MinimumBillableArea).HasPrecision(18, 4);
            entity.Property(x => x.AreaRoundingIncrement).HasPrecision(18, 4);
            entity.Property(x => x.CreatedBySubject)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.BusinessId,
                x.ProductType,
                x.MaterialType,
                x.SizeCode,
                x.PricingMethod,
                x.Version
            }).IsUnique();

            entity.HasIndex(x => new
            {
                x.BusinessId,
                x.ProductType,
                x.MaterialType,
                x.SizeCode,
                x.PricingMethod,
                x.IsActive
            });

            entity.HasOne<Business>()
                .WithMany()
                .HasForeignKey(x => x.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);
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