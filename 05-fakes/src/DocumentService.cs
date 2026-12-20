namespace Fakes;

/// <summary>
/// Абстракция хранилища документов (например, вместо настоящей БД).
/// </summary>
public interface IStorage
{
    void Save(string key, string value);
    string? Load(string key);
    bool Delete(string key);
}

/// <summary>
/// Сервис документов. Зависимость уже внедрена через конструктор.
/// Твоя задача: написать in-memory реализацию IStorage (fake) и протестировать сервис.
/// </summary>
public class DocumentService
{
    private readonly IStorage _storage;

    public DocumentService(IStorage storage)
    {
        _storage = storage;
    }

    public void Publish(string name, string content) => _storage.Save(name, content);

    public string? GetPublished(string name) => _storage.Load(name);

    public bool Remove(string name) => _storage.Delete(name);
}
