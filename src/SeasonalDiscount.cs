
namespace RetailPricingEngine;

public class SeasonalDiscount
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        if (amount >= 2000)
        {
            decimal discount = amount * 10 / 100;
            return amount - discount;
        }

        return amount;
    }
}
