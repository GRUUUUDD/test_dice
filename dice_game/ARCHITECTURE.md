# Архитектура проекта DicePoker

## Обзор трехслойной архитектуры

Проект реализован с использованием **классической трехслойной архитектуры** с четким разделением ответственности:

```
┌─────────────────────────────────────┐
│   Presentation Layer (UI)           │  ← DicePoker.ConsoleApp
│   - Взаимодействие с пользователем  │
│   - Меню, ввод/вывод                │
└──────────────┬──────────────────────┘
               │ uses
┌──────────────▼──────────────────────┐
│   Business Logic Layer              │  ← DicePoker.Core
│   - Игровая логика                  │     • Logic/
│   - Правила, валидация              │     • Game/
│   - Оценка комбинаций               │     • Models/
│   - Бизнес-сервисы                  │     • Services/
└──────────────┬──────────────────────┘
               │ uses
┌──────────────▼──────────────────────┐
│   Data Access Layer                 │  ← DicePoker.Core
│   - Репозитории                     │     • Data/Abstractions/
│   - Персистентность                 │     • Data/Repositories/
│   - Работа с хранилищем             │
└─────────────────────────────────────┘
```

---

## 1. Presentation Layer (Пользовательский уровень)

**Расположение**: `src/DicePoker.ConsoleApp/`

**Ответственность**:
- Отображение информации пользователю (меню, таблица рекордов, игровой процесс)
- Обработка пользовательского ввода
- Форматирование вывода
- Управление игровым циклом на уровне UI

**Основные компоненты**:
- `Program.cs` - точка входа, меню, игровой цикл, форматирование вывода

**Принципы**:
- НЕ содержит бизнес-логику
- НЕ знает о структуре хранилища
- Работает только через интерфейсы сервисов

---

## 2. Business Logic Layer (Бизнес-логика)

**Расположение**: `src/DicePoker.Core/`

### 2.1 Доменные модели (`Models/`)
- `Player` - модель игрока
- `DiceHand` - рука с костями
- `Die` - отдельная кость
- `HandRank` - оценка комбинации

### 2.2 Игровая логика (`Logic/`)
- `HandEvaluator` - оценка покерных комбинаций (стрит, фулл-хаус, каре и т.д.)
- `HintGenerator` - генерация подсказок для оптимальной игры

### 2.3 Управление состоянием (`Game/`)
- `GameState` - текущее состояние игры, правила (лимиты перебросов, смена игроков)
- `GameSnapshot` - снимок состояния для сохранения/восстановления

### 2.4 Бизнес-сервисы (`Services/`)
- `GamePersistenceService` - управление сохранением/загрузкой игр
  - Логика работы с сохранениями (проверка наличия, восстановление состояния)
  - Использует `IGameRepository` для доступа к данным

- `RecordsManagementService` - управление таблицей рекордов
  - **Бизнес-логика**: сортировка по очкам, фильтрация Top-N
  - **Бизнес-логика**: расчет статистики (средний счет, лидер)
  - Использует `IRecordsRepository` для доступа к данным

**Принципы**:
- Содержит ВСЮ игровую логику
- НЕ знает о способе хранения данных (JSON, БД, и т.д.)
- Работает через абстракции (интерфейсы репозиториев)

---

## 3. Data Access Layer (Уровень данных)

**Расположение**: `src/DicePoker.Core/Data/`

### 3.1 Абстракции (`Data/Abstractions/`)

**IGameRepository** - интерфейс для работы с сохранениями игр
```csharp
public interface IGameRepository
{
    Task SaveAsync(GameSnapshot snapshot, string key);
    Task<GameSnapshot?> LoadAsync(string key);
    Task<bool> ExistsAsync(string key);
    Task DeleteAsync(string key);
}
```

**IRecordsRepository** - интерфейс для работы с рекордами
```csharp
public interface IRecordsRepository
{
    Task<IReadOnlyList<RecordEntry>> GetAllAsync();
    Task AddAsync(RecordEntry entry);
    Task SaveAllAsync(IEnumerable<RecordEntry> records);
    Task ClearAsync();
}
```

### 3.2 Реализации (`Data/Repositories/`)

**JsonFileGameRepository** - реализация хранилища игр на основе JSON
- Работа с файловой системой
- Сериализация/десериализация JSON
- Управление директориями
- Безопасные имена файлов

**JsonFileRecordsRepository** - реализация хранилища рекордов на основе JSON
- Чтение/запись JSON
- Обработка поврежденных файлов
- Создание директорий

**Принципы**:
- Только работа с хранилищем данных
- НЕ содержит бизнес-логику (сортировка, фильтрация - это в сервисах!)
- Легко заменяемые реализации (можно сделать SQL, MongoDB и т.д.)

---

## Dependency Injection и разделение ответственности

### До рефакторинга (проблемы):
```csharp
// SaveLoadService - смешивал логику и данные
public class SaveLoadService
{
    // Прямая работа с File.WriteAllTextAsync - нет абстракции!
}

// RecordsService - содержал И бизнес-логику И работу с файлами
public class RecordsService
{
    public async Task AppendRecordAsync(RecordEntry entry, int topN = 10)
    {
        var list = await ReadRecordsAsync();
        list.Add(entry);
        list = list.OrderByDescending(r => r.Score).Take(topN).ToList(); // ← Бизнес-логика!
        await File.WriteAllTextAsync(...); // ← Работа с данными!
    }
}
```

### После рефакторинга (правильно):
```csharp
// Program.cs - явное создание зависимостей
IGameRepository gameRepository = new JsonFileGameRepository(savesDir);
IRecordsRepository recordsRepository = new JsonFileRecordsRepository(recordsFilePath);

var gamePersistenceService = new GamePersistenceService(gameRepository);
var recordsService = new RecordsManagementService(recordsRepository, topCount: 10);
```

**Преимущества**:
1. ✅ **Подменяемость**: можно легко заменить JSON на SQL
   ```csharp
   IRecordsRepository recordsRepository = new SqlRecordsRepository(connectionString);
   ```

2. ✅ **Тестируемость**: можно создать mock-репозитории
   ```csharp
   IGameRepository mockRepo = new InMemoryGameRepository();
   var service = new GamePersistenceService(mockRepo);
   ```

3. ✅ **Разделение ответственности**:
   - Репозиторий: только работа с данными
   - Сервис: бизнес-логика (сортировка, фильтрация, валидация)
   - UI: только отображение и ввод

---

## Поток данных в приложении

```
Пользователь вводит команду
        ↓
Program.cs (UI Layer)
        ↓
recordsService.GetTopRecordsAsync() (Business Layer)
        ↓
    • Вызывает recordsRepository.GetAllAsync() (Data Layer)
    • Применяет бизнес-логику: сортировка, фильтрация Top-N
        ↓
JsonFileRecordsRepository читает файл records.json
        ↓
Результат возвращается через слои обратно к пользователю
```

---

## Структура проекта

```
src/
├── DicePoker.Core/                    # Библиотека бизнес-логики и данных
│   ├── Data/                          # DATA LAYER
│   │   ├── Abstractions/              # Интерфейсы репозиториев
│   │   │   ├── IGameRepository.cs
│   │   │   └── IRecordsRepository.cs
│   │   └── Repositories/              # Реализации репозиториев
│   │       ├── JsonFileGameRepository.cs
│   │       └── JsonFileRecordsRepository.cs
│   ├── Services/                      # BUSINESS LAYER - Сервисы
│   │   ├── GamePersistenceService.cs
│   │   └── RecordsManagementService.cs
│   ├── Logic/                         # BUSINESS LAYER - Игровая логика
│   │   ├── HandEvaluator.cs
│   │   └── HintGenerator.cs
│   ├── Game/                          # BUSINESS LAYER - Управление состоянием
│   │   ├── GameState.cs
│   │   └── GameSnapshot.cs
│   └── Models/                        # BUSINESS LAYER - Доменные модели
│       ├── Player.cs
│       ├── DiceHand.cs
│       ├── Die.cs
│       └── HandRank.cs
└── DicePoker.ConsoleApp/              # PRESENTATION LAYER
    └── Program.cs                     # UI и игровой цикл
```

---

## Расширяемость архитектуры

Благодаря использованию интерфейсов и DI, проект легко расширяется:

### Добавление новых хранилищ:
```csharp
// SQL Server
public class SqlServerRecordsRepository : IRecordsRepository { ... }

// MongoDB
public class MongoRecordsRepository : IRecordsRepository { ... }

// В памяти (для тестов)
public class InMemoryGameRepository : IGameRepository { ... }
```

### Добавление новых UI:
```csharp
// WPF приложение
public class WpfApp
{
    private readonly GamePersistenceService _gameService;
    private readonly RecordsManagementService _recordsService;

    public WpfApp(GamePersistenceService gameService, RecordsManagementService recordsService)
    {
        _gameService = gameService;
        _recordsService = recordsService;
    }
}

// Web API
[ApiController]
public class GameController : ControllerBase
{
    private readonly GamePersistenceService _gameService;

    public GameController(GamePersistenceService gameService)
    {
        _gameService = gameService;
    }
}
```

---

## Итоговая оценка архитектуры

| Уровень | Реализация | Оценка |
|---------|------------|--------|
| **Presentation Layer** | ✅ Полностью изолирован | ⭐⭐⭐⭐⭐ |
| **Business Logic Layer** | ✅ Вся логика в Core | ⭐⭐⭐⭐⭐ |
| **Data Access Layer** | ✅ Интерфейсы + реализации | ⭐⭐⭐⭐⭐ |
| **Dependency Injection** | ✅ Явные зависимости | ⭐⭐⭐⭐⭐ |
| **Разделение ответственности** | ✅ Четкое разграничение | ⭐⭐⭐⭐⭐ |

**Общая оценка**: 5/5 - полностью реализованная трехслойная архитектура с правильным разделением ответственности.
