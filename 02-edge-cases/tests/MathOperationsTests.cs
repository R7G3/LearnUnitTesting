namespace EdgeCases.Tests;

[TestFixture]
public class MathOperationsTests
{
    // Пример «счастливого пути» — нормальный случай.
    [Test]
    public void Divide_ByTwo_ReturnsQuotient()
    {
        int result = MathOperations.Divide(6, 2);

        Assert.That(result, Is.EqualTo(3));
    }

    // TODO (задание): покрытие пограничных случаев — твоё.
    // Подсказки:
    // - деление на ноль должно бросать DivideByZeroException (Assert.Throws);
    // - делимое = 0;
    // - отрицательные числа;
    // - пустой массив в Average;
    // - один элемент в массиве.
}
