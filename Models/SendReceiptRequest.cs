namespace PrintHub.Api.Models;

public class SendReceiptRequest
{
    public Guid BusinessId { get; set; }

    public string JobId { get; set; } = string.Empty;

    public string ReceiptId { get; set; } = string.Empty;

    public string CustomerPhone { get; set; } = string.Empty;

    public string Channel { get; set; } = "WhatsApp";
}