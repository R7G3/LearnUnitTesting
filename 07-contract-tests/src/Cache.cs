namespace ContractTests;

/// <summary>
/// Контракт кэша. Любая реализация обязана вести себя именно так.
/// </summary>
public interface ICache
{
    void Set(string key, string value);
    string? Get(string key);
    bool Remove(string key);
    int Count { get; }
}

/// <summary>
/// «Правильная» реализация — эталон для контрактных тестов.
/// </summary>
public class MemoryCache : ICache
{
    private readonly Dictionary<string, string> _data = new();

    public void Set(string key, string value) => _data[key] = value;

    public string? Get(string key) => _data.TryGetValue(key, out var v) ? v : null;

    public bool Remove(string key) => _data.Remove(key);

    public int Count => _data.Count;
}

/// <summary>
/// Реализация С НАМЕРЕННЫМ БАГОМ: Get никогда не возвращает значения
/// (всегда null). Контрактные тесты должны это поймать.
/// </summary>
public class BuggyCache : ICache
{
    private readonly Dictionary<string, string> _data = new();

    public void Set(string key, string value) => _data[key] = value;

    public string? Get(string key) => null; // баг!

    public bool Remove(string key) => _data.Remove(key);

    public int Count => _data.Count;
}
