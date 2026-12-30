namespace PrintHub.Api.Models;

public sealed class BusinessPricingRuleResponse
{
    public Guid PricingRuleId { get; init; }
    public string ProductType { get; init; } = string.Empty;
    public string MaterialType { get; init; } = string.Empty;
    public string SizeCode { get; init; } = string.Empty;
    public string PricingMethod { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public string CurrencyCode { get; init; } = string.Empty;
    public int BatchSize { get; init; }
    public decimal MinimumBillableArea { get; init; }
    public decimal AreaRoundingIncrement { get; init; }
    public int Version { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
