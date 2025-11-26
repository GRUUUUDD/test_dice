namespace DicePoker.Core.Data.Abstractions;

/// <summary>
/// Абстракция для хранилища рекордов
/// </summary>
public interface IRecordsRepository
{
	/// <summary>
	/// Получает все рекорды
	/// </summary>
	Task<IReadOnlyList<RecordEntry>> GetAllAsync();

	/// <summary>
	/// Добавляет новый рекорд
	/// </summary>
	Task AddAsync(RecordEntry entry);

	/// <summary>
	/// Сохраняет список рекордов (полная перезапись)
	/// </summary>
	Task SaveAllAsync(IEnumerable<RecordEntry> records);

	/// <summary>
	/// Очищает все рекорды
	/// </summary>
	Task ClearAsync();
}

/// <summary>
/// Запись о рекорде игрока
/// </summary>
public sealed record RecordEntry(string PlayerName, int Score);
