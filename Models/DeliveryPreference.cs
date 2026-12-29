namespace PrintHub.Api.Models;

public class DeliveryPreference
{
    public Guid PreferenceId { get; set; } = Guid.NewGuid();

    public Guid BusinessId { get; set; }

    public string JobId { get; set; } = string.Empty;

    public string CustomerPhone { get; set; } = string.Empty;

    public string Preference { get; set; } = "Unknown";

    public string ResponseMessageId { get; set; } = string.Empty;

    public DateTime? RespondedAtUtc { get; set; }

    public string Status { get; set; } = "AwaitingResponse";
}