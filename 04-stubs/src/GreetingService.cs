namespace Stubs;

/// <summary>
/// Абстракция времени — зависимость, которую можно подменить в тестах.
/// </summary>
public interface IClock
{
    DateTime Now { get; }
}

/// <summary>
/// Абстракция хранилища пользователей.
/// </summary>
public interface IUserRepository
{
    string GetUsername(int userId);
}

/// <summary>
/// Сервис приветствий. Зависимости уже вынесены через конструктор —
/// твоя задача: написать заглушки (stubs) для интерфейсов и протестировать сервис.
/// </summary>
public class GreetingService
{
    private readonly IUserRepository _users;
    private readonly IClock _clock;

    public GreetingService(IUserRepository users, IClock clock)
    {
        _users = users;
        _clock = clock;
    }

    public string Greet(int userId)
    {
        var name = _users.GetUsername(userId);
        return $"Good day, {name}! Current time: {_clock.Now:HH:mm}.";
    }
}
