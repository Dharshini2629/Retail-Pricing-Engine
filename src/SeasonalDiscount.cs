@'
namespace RetailPricingEngine;

public class SeasonalDiscount
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        return amount;
    }
}
'@ | Set-Content src/SeasonalDiscount.cs