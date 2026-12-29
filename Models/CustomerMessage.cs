namespace PrintHub.Api.Models;

public class CustomerMessage
{
    public Guid MessageId { get; set; } = Guid.NewGuid();

    public Guid BusinessId { get; set; }

    public string JobId { get; set; } = string.Empty;

    public string CustomerPhone { get; set; } = string.Empty;

    public string Channel { get; set; } = "WhatsApp";

    public string Direction { get; set; } = "Outbound";

    public string MessageType { get; set; } = "Text";

    public string MessageBody { get; set; } = string.Empty;

    public string ProviderMessageId { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? SentAtUtc { get; set; }

    public DateTime? DeliveredAtUtc { get; set; }

    public DateTime? ReadAtUtc { get; set; }
}
