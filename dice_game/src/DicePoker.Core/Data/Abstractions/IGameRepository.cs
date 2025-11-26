using DicePoker.Core.Game;

namespace DicePoker.Core.Data.Abstractions;

/// <summary>
/// Абстракция для хранилища состояний игры
/// </summary>
public interface IGameRepository
{
	/// <summary>
	/// Сохраняет снимок игры
	/// </summary>
	Task SaveAsync(GameSnapshot snapshot, string key);

	/// <summary>
	/// Загружает снимок игры
	/// </summary>
	Task<GameSnapshot?> LoadAsync(string key);

	/// <summary>
	/// Проверяет существование сохранения
	/// </summary>
	Task<bool> ExistsAsync(string key);

	/// <summary>
	/// Удаляет сохранение
	/// </summary>
	Task DeleteAsync(string key);
}
