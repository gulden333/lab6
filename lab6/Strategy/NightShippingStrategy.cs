namespace lab6.Strategy;

// Night delivery: увеличивает стоимость на фиксированную сумму (например, +7)
public class NightShippingStrategy : IShippingStrategy
{
    private readonly IShippingStrategy _baseStrategy;
    private readonly decimal _nightSurcharge;

    // Можно обернуть любую базовую стратегию, либо использовать отдельную формулу.
    public NightShippingStrategy(IShippingStrategy baseStrategy, decimal nightSurcharge = 7m)
    {
        _baseStrategy = baseStrategy ?? throw new ArgumentNullException(nameof(baseStrategy));
        _nightSurcharge = nightSurcharge;
    }

    public decimal CalculateShippingCost(decimal weight, decimal distance)
    {
        return _baseStrategy.CalculateShippingCost(weight, distance) + _nightSurcharge;
    }
}