using System.ComponentModel.DataAnnotations;

namespace PrintHub.Api.Models;

public class RegisterBusinessRequest
{
    [Required, StringLength(200, MinimumLength = 2)]
    public string BusinessName { get; set; } = "";

    [Required, StringLength(150)]
    public string OwnerName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, Phone]
    public string PhoneNumber { get; set; } = "";

    [Required, StringLength(200)]
    public string Address { get; set; } = "";

    [Required, StringLength(100)]
    public string Country { get; set; } = "Ghana";

    [Required, MinLength(12)]
    public string Password { get; set; } = "";
}