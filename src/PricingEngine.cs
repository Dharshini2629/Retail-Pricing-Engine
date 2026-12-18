namespace RetailPricingEngine;

public class PricingEngine
{
    private readonly DiscountRules _rules;

    public PricingEngine(DiscountRules rules)
    {
        _rules = rules;
    }

    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        if (amount >= _rules.MinimumPurchaseAmount)
        {
            decimal discount = amount * _rules.FestiveDiscount / 100;
            return amount - discount;
        }

        return amount;
    }
}