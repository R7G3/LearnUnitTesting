namespace Mocks;

/// <summary>
/// Абстракция оповещений (например, отправка сообщений).
/// </summary>
public interface INotifier
{
    void Notify(string message);

    /// <summary>
    /// Доступен ли нотификатор (например, подключена ли сеть).
    /// </summary>
    bool IsAvailable();
}

/// <summary>
/// Сервис отчётов. Зависимость внедрена через конструктор.
/// Твоя задача: протестировать взаимодействие с INotifier через Moq.
/// </summary>
public class ReportService
{
    private readonly INotifier _notifier;

    public ReportService(INotifier notifier)
    {
        _notifier = notifier;
    }

    public void GenerateReport(int errorCount)
    {
        _notifier.Notify($"Report generated. Errors: {errorCount}");
    }

    /// <summary>
    /// Отправляет сообщение, только если нотификатор доступен.
    /// Твоя задача: протестировать оба пути (доступен / недоступен).
    /// </summary>
    public bool SendIfPossible(string message)
    {
        if (!_notifier.IsAvailable())
            return false;

        _notifier.Notify(message);
        return true;
    }
}
