using Dependencies;

namespace Dependencies.Tests;

[TestFixture]
public class OrderServiceTests
{
    // Пример: чистую часть (без зависимостей) тестировать уже сейчас можно.
    [Test]
    public void CalculateTotal_PriceAndQuantity_ReturnsProduct()
    {
        var service = new OrderService();

        var total = service.CalculateTotal(10m, 3);

        Assert.That(total, Is.EqualTo(30m));
    }

    // TODO (задание):
    // 1. Вынеси зависимость: создай интерфейс IEmailService и передавай
    //    его в OrderService через конструктор (dependency injection).
    // 2. После рефакторинга попробуй протестировать PlaceOrder:
    //    передай в конструктор простую заглушку, которая запоминает
    //    отправленное сообщение, и проверь его в тесте.
}
