using TestSmells;

namespace TestSmells.Tests;

/// <summary>
/// ВНИМАНИЕ: эти тесты специально написаны с запахами.
/// Сейчас они все зелёные, но написаны плохо.
/// Твоя задача — найти запахи, исправить тесты и объяснить каждый в комментариях.
/// </summary>
[TestFixture]
public class PriceCalculatorTests
{
    // Запах №1: плохое имя + слабый ассерт + магические числа +
    // проверка нескольких вещей в одном тесте + чтение внутреннего состояния.
    [Test]
    public void Test1()
    {
        var calculator = new PriceCalculator();
        var result = calculator.CalculateDiscount(100);
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.EqualTo(5));
        Assert.That(calculator.LastInput, Is.EqualTo(100));
    }

    // Запах №2: дублирование setup-кода и проверок из Test1.
    [Test]
    public void DiscountCheck()
    {
        var calculator = new PriceCalculator();
        var result = calculator.CalculateDiscount(100);
        Assert.That(result, Is.EqualTo(5));
    }

    // Запах №3: тест завязан на внутреннее состояние (статический счётчик).
    [Test]
    public void CallCountTest()
    {
        var before = PriceCalculator.GetCallCount();
        var calculator = new PriceCalculator();
        calculator.CalculateDiscount(50);
        Assert.That(PriceCalculator.GetCallCount(), Is.EqualTo(before + 1));
    }

    // Запах №4: тест проверяет не поведение, а факт «не null».
    [Test]
    public void PremiumDiscount()
    {
        var calculator = new PriceCalculator();
        var result = calculator.CalculateDiscount(500, isPremium: true);
        Assert.That(result, Is.Not.Null);
    }

    // TODO:
    // 1. Переименуй тесты в формате «метод_условие_ожидание».
    // 2. Убери дублирование (helper или parameterized tests).
    // 3. Убери зависимость от внутреннего состояния (LastInput, счётчик).
    // 4. Замени слабые ассерты на точные.
    // 5. Ответь: что из класса PriceCalculator стоит убрать/спрятать,
    //    чтобы тесты не чувствовали внутренние детали?
}
