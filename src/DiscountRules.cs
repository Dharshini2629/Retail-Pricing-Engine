@'
namespace RetailPricingEngine;

public class DiscountRules
{
    public decimal FestiveDiscount { get; set; } = 25;
    public decimal MinimumPurchaseAmount { get; set; } = 1200;
}
'@ | Set-Content src/DiscountRules.cs