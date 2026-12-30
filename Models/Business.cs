namespace PrintHub.Api.Models;

public class Business
{
    public Guid BusinessId { get; set; } = Guid.NewGuid();

    public string OwnerSubject { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = "GHS";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } =
        DateTime.UtcNow;
    public string Address { get; set; } = "";

    public string Country { get; set; } = "Ghana";

    public bool IsVerified { get; set; } = false;

    public DateTime? VerifiedAtUtc { get; set; }
}