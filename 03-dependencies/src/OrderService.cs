namespace Dependencies;

/// <summary>
/// «Почтовый» сервис — имитация внешней зависимости.
/// </summary>
public class EmailService
{
    public void Send(string message) => Console.WriteLine(message);
}

/// <summary>
/// Сервис заказов. Обрати внимание: зависимость создаётся ВНУТРИ класса.
/// Из-за этого PlaceOrder нельзя нормально протестировать —
/// тест не может подменить отправку писем.
/// </summary>
public class OrderService
{
    // Скрытая зависимость, зашитая внутрь класса:
    private readonly EmailService _email = new EmailService();

    public decimal CalculateTotal(decimal price, int quantity) => price * quantity;

    public void PlaceOrder(decimal price, int quantity)
    {
        var total = CalculateTotal(price, quantity);
        _email.Send($"Order placed. Total: {total}");
    }
}
