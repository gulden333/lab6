namespace lab6.Strategy;

// International: weight * 1.0 + distance * 0.5 + 15
public class InternationalShippingStrategy : IShippingStrategy
{
    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return weight * 1.0m + distance * 0.5m + 15m;
    }
}