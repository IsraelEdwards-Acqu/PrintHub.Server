using Microsoft.AspNetCore.Identity;

namespace PrintHub.Api.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    // The printing business this employee belongs to.
    public Guid BusinessId { get; set; }

    // Employee's full name.
    public string FullName { get; set; } = string.Empty;

    // Allows administrators to disable accounts.
    public bool IsActive { get; set; } = true;

    // Account creation timestamp.
    public DateTime CreatedAtUtc { get; set; } =
        DateTime.UtcNow;
    public bool MustChangePassword { get; set; } = false;
}