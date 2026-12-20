using SimpleTests;

namespace SimpleTests.Tests;

[TestFixture]
public class CalculatorTests
{
    // Пример теста: обрати внимание на структуру Arrange–Act–Assert
    // и на имя теста: что тестируем / при каких условиях / чего ждём.
    [Test]
    public void Add_TwoPositiveNumbers_ReturnsSum()
    {
        // Arrange — подготовка
        var calculator = new Calculator();
        int a = 2;
        int b = 3;

        // Act — действие
        int result = calculator.Add(a, b);

        // Assert — проверка
        Assert.That(result, Is.EqualTo(5));
    }

    // Второй пример: параметризованный тест через [TestCase].
    // Один метод теста — много наборов аргументов. NUnit прогонит его
    // три раза (по одному на каждый [TestCase]) и покажет каждый как
    // отдельный результат. Это удобный способ избежать дублирования
    // однотипных проверок.
    [TestCase(2, 3, 5)]
    [TestCase(-1, 1, 0)]
    [TestCase(0, 0, 0)]
    public void Add_DifferentPairs_ReturnsExpectedSum(int a, int b, int expected)
    {
        var calculator = new Calculator();

        var result = calculator.Add(a, b);

        Assert.That(result, Is.EqualTo(expected));
    }

    // TODO (задание): напиши тесты для Subtract и Multiply по образцу.
    // Подсказка: для Subtract и Multiply используй [TestCase] —
    // добавь наборы с отрицательными числами и нулём.
}
