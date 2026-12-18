@'
namespace RetailPricingEngine;

public class PricingEngine
{
    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Purchase amount must be positive");

        return amount * 0.95m;
    }
}
'@ | Set-Content src/PricingEngine.cs