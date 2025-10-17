namespace lab6.Strategy;

// Express: (weight * 0.75 + distance * 0.2) + 10
public class ExpressShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return (weight * 0.75m + distance * 0.2m) + 10m;
    }
}