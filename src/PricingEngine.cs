// @'
// namespace RetailPricingEngine;

// public class PricingEngine
// {
//     public decimal CalculateFinalPrice(decimal amount)
//     {
//         if (amount < 0)
// <<<<<<< HEAD
//             throw new ArgumentException("Purchase amount must be positive");

//         return amount * 0.95m;
// =======
//             throw new ArgumentException("Invalid purchase amount");

//         return amount * 0.90m;
// >>>>>>> feature/discount-update
//     }
// }
// '@ | Set-Content src/PricingEngine.cs

namespace RetailPricingEngine;

public class PricingEngine
{
    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        return amount * 0.90m;
    }
}