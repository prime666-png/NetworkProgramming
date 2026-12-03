using System.Text;

namespace Lab01.NetTools.Services;

/// <summary>
/// Сервис сохранения истории запросов в текстовый файл (Дополнительное задание 2.3.1).
/// </summary>
public class HistoryLoggerService
{
    private readonly string _historyFilePath;

    public HistoryLoggerService(string historyFilePath = "history.txt")
    {
        _historyFilePath = historyFilePath;
    }

    public async Task LogAsync(string operation, string details, long elapsedMs)
    {
        try
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Операция: {operation} | Время: {elapsedMs} мс | Результат: {details}{Environment.NewLine}";
            await File.AppendAllTextAsync(_historyFilePath, entry, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Предупреждение] Не удалось записать историю в файл: {ex.Message}");
        }
    }

    public async Task<string> ReadHistoryAsync()
    {
        if (!File.Exists(_historyFilePath))
            return "История запросов пуста (файл ещё не создан).";

        return await File.ReadAllTextAsync(_historyFilePath, Encoding.UTF8);
    }
}
