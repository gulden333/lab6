namespace lab6.Strategy;

public class DeliveryContext
{
    private IShippingStrategy _shippingStrategy;

    public void SetShippingStrategy(IShippingStrategy strategy)
    {
        _shippingStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public decimal CalculateCost(decimal weight, decimal distance)
    {
        if (_shippingStrategy == null)
            throw new InvalidOperationException("Стратегия доставки не установлена.");

        // Валидация входных данных
        if (weight < 0) throw new ArgumentException("Вес не может быть отрицательным.", nameof(weight));
        if (distance < 0) throw new ArgumentException("Расстояние не может быть отрицательным.", nameof(distance));

        return _shippingStrategy.CalculateShippingCost(weight, distance);
    }
}