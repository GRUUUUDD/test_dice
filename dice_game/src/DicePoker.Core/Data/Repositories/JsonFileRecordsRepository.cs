using System.Text.Json;
using DicePoker.Core.Data.Abstractions;

namespace DicePoker.Core.Data.Repositories;

/// <summary>
/// Реализация репозитория рекордов на основе JSON файлов
/// </summary>
public sealed class JsonFileRecordsRepository : IRecordsRepository
{
	private readonly string _filePath;
	private readonly JsonSerializerOptions _jsonOptions;

	public JsonFileRecordsRepository(string filePath)
	{
		_filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
		_jsonOptions = new JsonSerializerOptions
		{
			WriteIndented = true
		};
	}

	public async Task<IReadOnlyList<RecordEntry>> GetAllAsync()
	{
		if (!File.Exists(_filePath))
			return new List<RecordEntry>();

		try
		{
			var json = await File.ReadAllTextAsync(_filePath);
			var records = JsonSerializer.Deserialize<List<RecordEntry>>(json, _jsonOptions);
			return records ?? new List<RecordEntry>();
		}
		catch (JsonException)
		{
			// Если файл поврежден, возвращаем пустой список
			return new List<RecordEntry>();
		}
	}

	public async Task AddAsync(RecordEntry entry)
	{
		if (entry == null) throw new ArgumentNullException(nameof(entry));

		var records = (await GetAllAsync()).ToList();
		records.Add(entry);
		await SaveAllAsync(records);
	}

	public async Task SaveAllAsync(IEnumerable<RecordEntry> records)
	{
		if (records == null) throw new ArgumentNullException(nameof(records));

		EnsureDirectoryExists();

		var recordsList = records.ToList();
		var json = JsonSerializer.Serialize(recordsList, _jsonOptions);
		await File.WriteAllTextAsync(_filePath, json);
	}

	public Task ClearAsync()
	{
		if (File.Exists(_filePath))
			File.Delete(_filePath);

		return Task.CompletedTask;
	}

	private void EnsureDirectoryExists()
	{
		var directory = Path.GetDirectoryName(_filePath);
		if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
	}
}
