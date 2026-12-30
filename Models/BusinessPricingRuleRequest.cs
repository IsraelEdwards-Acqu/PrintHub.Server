using System.ComponentModel.DataAnnotations;

namespace PrintHub.Api.Models;

public sealed class BusinessPricingRuleRequest
{
    [Required, StringLength(100)]
    public string ProductType { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string MaterialType { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string SizeCode { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string PricingMethod { get; set; } = "PerSheet";

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal UnitPrice { get; set; }

    [Required, RegularExpression("^[A-Za-z]{3}$")]
    public string CurrencyCode { get; set; } = "GHS";

    [Range(1, 100000)]
    public int BatchSize { get; set; } = 1;

    [Range(typeof(decimal), "0", "999999999")]
    public decimal MinimumBillableArea { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal AreaRoundingIncrement { get; set; }
}
