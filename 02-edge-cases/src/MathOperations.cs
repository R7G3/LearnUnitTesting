namespace EdgeCases;

/// <summary>
/// Математические операции с «неудобными» краями: ноль, пустота, переполнение.
/// </summary>
public static class MathOperations
{
    public static int Divide(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("Cannot divide by zero.");

        return a / b;
    }

    public static double Average(int[] numbers)
    {
        if (numbers.Length == 0)
            throw new ArgumentException("Array must not be empty.", nameof(numbers));

        return numbers.Sum() / (double)numbers.Length;
    }
}
