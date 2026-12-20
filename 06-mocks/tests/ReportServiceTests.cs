using Mocks;
using Moq;

namespace Mocks.Tests;

[TestFixture]
public class ReportServiceTests
{
    // Пример работы с Moq. Обрати внимание на три приёма:
    // 1. создание мока: new Mock<INotifier>() и .Object для передачи в сервис;
    // 2. проверка КОЛИЧЕСТВА вызовов: Verify(..., Times.Once());
    // 3. проверка АРГУМЕНТА: It.Is<string>(...) — лямбда внутри Verify.
    [Test]
    public void GenerateReport_NotifierCalledOnce_WithErrorCount()
    {
        // Arrange
        var notifier = new Mock<INotifier>();
        var service = new ReportService(notifier.Object);

        // Act
        service.GenerateReport(5);

        // Assert — взаимодействие, а не состояние
        notifier.Verify(n => n.Notify(It.Is<string>(s => s.Contains("5"))), Times.Once());
    }

    // TODO (задание) — протестируй SendIfPossible САМ:
    // 1. Научись у мока возвращать значение через Setup:
    //    notifier.Setup(n => n.IsAvailable()).Returns(true);
    // 2. Тест «нотификатор доступен»:
    //    - Setup на IsAvailable() → true;
    //    - SendIfPossible возвращает true;
    //    - Verify, что Notify вызван ровно раз с тем же сообщением.
    // 3. Тест «нотификатор недоступен»:
    //    - Setup на IsAvailable() → false;
    //    - SendIfPossible возвращает false;
    //    - Verify, что Notify НЕ вызывался: Verify(..., Times.Never()).
    // 4. Эксперимент: проверь, что Verify падает, если mock не вызывали
    //    (убери вызов сервиса и посмотри на ошибку).
    // 5. В комментарии: когда лучше mock, а когда — stub/fake из блоков 4–5?
}
