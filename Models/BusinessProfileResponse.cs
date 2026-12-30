namespace PrintHub.Api.Models;

public sealed class BusinessProfileResponse
{
    public Guid BusinessId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
}
