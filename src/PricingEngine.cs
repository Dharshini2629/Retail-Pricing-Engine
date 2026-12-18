public class PricingEngine
{
    public decimal CalculateFinalPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative");

        return amount * 0.80m;
        if (amount == 0)
            throw new ArgumentException("Amount must be greater than zero");
    }
}