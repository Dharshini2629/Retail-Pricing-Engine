@'
namespace RetailPricingEngine;

public class DiscountRules
{
    public decimal FestiveDiscount { get; set; } = 15;
    public decimal MinimumPurchaseAmount { get; set; } = 800;
}
'@ | Set-Content src/DiscountRules.cs