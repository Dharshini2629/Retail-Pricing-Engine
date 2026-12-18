@'
namespace RetailPricingEngine;

public class SeasonalDiscount
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Seasonal amount must be positive");

        return amount * 0.90m;
    }
}
'@ | Set-Content src/SeasonalDiscount.cs