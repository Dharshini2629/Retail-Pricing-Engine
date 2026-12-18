// @'
// namespace RetailPricingEngine;

// public class DiscountRules
// {
// <<<<<<< HEAD
//     public decimal FestiveDiscount { get; set; } = 15;
//     public decimal MinimumPurchaseAmount { get; set; } = 800;
// =======
//     public decimal FestiveDiscount { get; set; } = 25;
//     public decimal MinimumPurchaseAmount { get; set; } = 1200;
// >>>>>>> feature/discount-update
// }
// '@ | Set-Content src/DiscountRules.cs

namespace RetailPricingEngine;

public class DiscountRules
{
    public decimal FestiveDiscount { get; set; } = 20;
    public decimal MinimumPurchaseAmount { get; set; } = 1000;
}