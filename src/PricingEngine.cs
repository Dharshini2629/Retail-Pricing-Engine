@'
namespace RetailPricingEngine;

public class PricingEngine
{
    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        return amount;
    }
}
'@ | Set-Content src/PricingEngine.cs