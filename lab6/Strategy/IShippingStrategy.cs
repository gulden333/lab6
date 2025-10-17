namespace lab6.Strategy;

public interface IShippingStrategy
{
    decimal CalculateShippingCost(decimal weight, decimal distance);
}