namespace LegacyRefactor;

public class Order
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

/// <summary>
/// «Трудный» код: зависимости зашиты внутрь, время и случайность
/// жёстко закодированы, цены «достаются из базы» статическим вызовом.
/// Твоя задача: сделать этот класс тестопригодным и покрыть тестами.
/// </summary>
internal class OrderProcessor
{
    // Зависимость создаётся внутри — подменить её в тесте нельзя:
    private readonly EmailService _emailService = new EmailService();

    // Случайность внутри — тесты становятся недетерминированными:
    private readonly Random _random = new Random();

    public decimal ProcessOrder(Order order)
    {
        // «Цена из базы» — статический вызов, в тесте не управляется:
        var price = GetPriceFromDb(order.ProductId);

        // Время — жёстко зашито: поведение зависит от дня недели:
        var discount = DateTime.Now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
            ? 0.10m
            : 0.05m;

        // Случайный «сбор за обработку»:
        var fee = _random.Next(1, 10);

        var total = price * order.Quantity * (1 - discount) + fee;
        _emailService.Send($"Order {order.ProductId} processed. Total: {total}");
        return total;
    }

    private static decimal GetPriceFromDb(int productId) => productId * 1.5m;
}

internal class EmailService
{
    public void Send(string message) => Console.WriteLine(message);
}
