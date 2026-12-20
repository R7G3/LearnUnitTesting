namespace TestSmells;

/// <summary>
/// Класс с намеренными «дырками» для тестов: публичное поле LastInput
/// и статический счётчик — всё, что тесты не должны трогать.
/// </summary>
public class PriceCalculator
{
    private static int _callCount;

    public int LastInput { get; private set; }

    public decimal CalculateDiscount(decimal price, bool isPremium = false)
    {
        _callCount++;
        LastInput = (int)price;
        var rate = isPremium ? 0.10m : 0.05m;
        return Math.Round(price * rate);
    }

    public static int GetCallCount() => _callCount;
}
