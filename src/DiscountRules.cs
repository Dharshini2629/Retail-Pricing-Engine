@'
namespace RetailPricingEngine;

public class DiscountRules
{
    public decimal FestiveDiscount { get; set; } = 20;
    public decimal MinimumPurchaseAmount { get; set; } = 1000;
}
'@ | Set-Content src/DiscountRules.cs