@'
namespace RetailPricingEngine;

public class PricingEngine
{
    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Invalid purchase amount");

        return amount * 0.90m;
    }
}
'@ | Set-Content src/PricingEngine.cs