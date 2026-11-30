using System.Text.Encodings.Web;
using System.Text.Json;


JsonSerializerOptions prettyOptions = new()
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};


// === Часть 1. Первый JSON ===



Player player1 = new()
{
    Name = "Алексей",
    Level = 12
};


string compactJson = JsonSerializer.Serialize(player1);
Console.WriteLine("Компактный JSON:");
Console.WriteLine(compactJson);


string indentedJson = JsonSerializer.Serialize(player1, prettyOptions);
Console.WriteLine("\nФорматированный JSON:");
Console.WriteLine(indentedJson);




//имеет тип string. Это связано с тем, что JSON является текстовым форматом обмена и хранения данных



// === Часть 2. JSON -> объект ===



Player? restoredPlayer1 = JsonSerializer.Deserialize<Player>(indentedJson);
if (restoredPlayer1 != null)
{
    Console.WriteLine($"{restoredPlayer1.Name}, уровень {restoredPlayer1.Level}");
}

string manualJson = """
{
  "Name": "Мария",
  "Level": 75
}
""";

Player? manualPlayer = JsonSerializer.Deserialize<Player>(manualJson);
if (manualPlayer != null)
{
    Console.WriteLine($"{manualPlayer.Name}, уровень {manualPlayer.Level}");
}



// === Часть 3. JSON + файл ===



string playerFilePath = "player.json";
string jsonToSave = JsonSerializer.Serialize(player1, prettyOptions);
File.WriteAllText(playerFilePath, jsonToSave);

string readFromFile = File.ReadAllText(playerFilePath);
Player? loadedPlayer = JsonSerializer.Deserialize<Player>(readFromFile);

if (loadedPlayer != null)
{
    Console.WriteLine($"{playerFilePath}: {loadedPlayer.Name}, уровень {loadedPlayer.Level}");
}



// === Часть 4. Коллекция объектов ===


List<Player> playersList =
[
    new Player { Name = "Дмитрий", Level = 10 },
    new Player { Name = "Елена", Level = 25 },
    new Player { Name = "Игорь", Level = 42 },
    new Player { Name = "Ольга", Level = 8 }
];

string playersFilePath = "players.json";
string playersJson = JsonSerializer.Serialize(playersList, prettyOptions);
File.WriteAllText(playersFilePath, playersJson);

string loadedPlayersJson = File.ReadAllText(playersFilePath);
List<Player>? restoredPlayers = JsonSerializer.Deserialize<List<Player>>(loadedPlayersJson);

if (restoredPlayers != null && restoredPlayers.Count >= 2)
{
    Console.WriteLine($"Загружено игроков: {restoredPlayers.Count}");
    Console.WriteLine($"Первый игрок: {restoredPlayers[0].Name}");
    Console.WriteLine($"Уровень второго игрока ({restoredPlayers[1].Name}): {restoredPlayers[1].Level}");
}



// === Эксперимент: некорректный JSON ===


string brokenJson = """
[
  { "Name": "Дмитрий", "Level": 10 },
  { "Name": "Елена", "Level": "не_число"
""";

try
{
    List<Player>? brokenResult = JsonSerializer.Deserialize<List<Player>>(brokenJson);
}
catch (JsonException ex)
{
    Console.WriteLine($"Ошибка JSON: {ex.Message}");
}

/*
 * Возникает исключение типа System.Text.Json.JsonException.
 * Оно появляется если:
 * 1) Нарушен синтаксис JSON
 * 2) Типы данных в JSON не совпадают
 */


// === Итоговая задача. Настройки игры ===

GameSettings currentSettings = new()
{
    PlayerName = "Артём",
    Volume = 80,
    FullScreen = true,
    Difficulty = Difficulty.Hard
};

string settingsPath = "settings.json";
string settingsJson = JsonSerializer.Serialize(currentSettings, prettyOptions);
File.WriteAllText(settingsPath, settingsJson);
Console.WriteLine($"Настройки сохранены в {settingsPath}\n");

Console.WriteLine("Загрузка настроек...\n");
if (File.Exists(settingsPath))
{
    string loadedSettingsText = File.ReadAllText(settingsPath);
    GameSettings? loadedSettings = JsonSerializer.Deserialize<GameSettings>(loadedSettingsText);

    if (loadedSettings != null)
    {
        string fullScreenText = loadedSettings.FullScreen ? "да" : "нет";
        Console.WriteLine($"Игрок: {loadedSettings.PlayerName}");
        Console.WriteLine($"Громкость: {loadedSettings.Volume}");
        Console.WriteLine($"Полный экран: {fullScreenText}");
        Console.WriteLine($"Сложность: {loadedSettings.Difficulty}");
    }
}
else
{
    Console.WriteLine("Файл настроек не найден!");
}



// === Самостоятельное задание ★ ===

Book singleBook = new()
{
    Title = "Пикник на обочине",
    Author = "Аркадий и Борис Стругацкие",
    Year = 1972,
    IsAvailable = true
};

string singleBookJson = JsonSerializer.Serialize(singleBook, prettyOptions);
Console.WriteLine(singleBookJson);

Book? restoredBook = JsonSerializer.Deserialize<Book>(singleBookJson);
if (restoredBook != null)
{
    Console.WriteLine($"Восстановлена книга: {restoredBook.Title} ({restoredBook.Author}, {restoredBook.Year})");
}



// === Самостоятельное задание ★★ ===

List<Book> booksCatalog =
[
    singleBook,
    new Book { Title = "Солярис", Author = "Станислав Лем", Year = 1961, IsAvailable = false },
    new Book { Title = "Дюна", Author = "Фрэнк Герберт", Year = 1965, IsAvailable = true }
];

string booksFile = "books.json";
File.WriteAllText(booksFile, JsonSerializer.Serialize(booksCatalog, prettyOptions));

List<Book>? loadedBooks = JsonSerializer.Deserialize<List<Book>>(File.ReadAllText(booksFile));
if (loadedBooks != null)
{
    Console.WriteLine($"Всего книг в файле: {loadedBooks.Count}");
    Console.WriteLine($"Вторая книга: «{loadedBooks[1].Title}», доступна: {loadedBooks[1].IsAvailable}");
}



// === Самостоятельное задание ★★★ ===


LibraryState myLibrary = new()
{
    Books = booksCatalog,
    GenreCounts = new Dictionary<string, int>
    {
        ["Научная фантастика"] = 3,
        ["Классика"] = 12
    }
};

string libraryFile = "library.json";
File.WriteAllText(libraryFile, JsonSerializer.Serialize(myLibrary, prettyOptions));

LibraryState? restoredLibrary = JsonSerializer.Deserialize<LibraryState>(File.ReadAllText(libraryFile));
if (restoredLibrary != null)
{
    Console.WriteLine($"Книг в библиотеке: {restoredLibrary.Books.Count}");
    Console.WriteLine($"Жанр 'Научная фантастика': {restoredLibrary.GenreCounts["Научная фантастика"]} шт.");
}


class Player
{
    public string Name { get; set; } = "";
    public int Level { get; set; }
}

class GameSettings
{
    public string PlayerName { get; set; } = "";
    public int Volume { get; set; }
    public bool FullScreen { get; set; }
    public Difficulty Difficulty { get; set; }
}

enum Difficulty
{
    Easy,
    Normal,
    Hard
}

class Book
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
}

class LibraryState
{
    public List<Book> Books { get; set; } = [];
    public Dictionary<string, int> GenreCounts { get; set; } = [];
}