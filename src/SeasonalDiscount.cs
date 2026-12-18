@'
namespace RetailPricingEngine;

public class SeasonalDiscount
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Invalid seasonal amount");

        return amount * 0.88m;
    }
}
'@ | Set-Content src/SeasonalDiscount.cs