namespace lab6.Strategy;

// Standard: weight * 0.5 + distance * 0.1
public class StandardShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return weight * 0.5m + distance * 0.1m;
    }
}