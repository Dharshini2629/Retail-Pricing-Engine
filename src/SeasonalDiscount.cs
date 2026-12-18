// @'
// namespace RetailPricingEngine;

// public class SeasonalDiscount
// {
//     public decimal ApplyDiscount(decimal amount)
//     {
//         if (amount < 0)
// <<<<<<< HEAD
//             throw new ArgumentException("Seasonal amount must be positive");

//         return amount * 0.90m;
// =======
//             throw new ArgumentException("Invalid seasonal amount");

//         return amount * 0.88m;git status
// >>>>>>> feature/discount-update
//     }
// }
// '@ | Set-Content src/SeasonalDiscount.cs


namespace RetailPricingEngine;

public class SeasonalDiscount
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        return amount * 0.88m;
    }
}