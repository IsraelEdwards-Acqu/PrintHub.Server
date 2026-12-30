namespace PrintHub.Api.Models;

public sealed class BusinessPricingRule
{
    public Guid PricingRuleId { get; set; } = Guid.NewGuid();
    public Guid BusinessId { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public string MaterialType { get; set; } = string.Empty;
    public string SizeCode { get; set; } = string.Empty;
    public string PricingMethod { get; set; } = "PerSheet";
    public decimal UnitPrice { get; set; }
    public string CurrencyCode { get; set; } = "GHS";
    public int BatchSize { get; set; } = 1;
    public decimal MinimumBillableArea { get; set; }
    public decimal AreaRoundingIncrement { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBySubject { get; set; } = string.Empty;
}
