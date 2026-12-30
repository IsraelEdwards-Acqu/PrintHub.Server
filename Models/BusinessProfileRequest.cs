using System.ComponentModel.DataAnnotations;

namespace PrintHub.Api.Models;

public sealed class BusinessProfileRequest
{
    [Required, StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 2)]
    public string Country { get; set; } = string.Empty;

    [Required, RegularExpression("^[A-Za-z]{3}$")]
    public string CurrencyCode { get; set; } = "GHS";
}
