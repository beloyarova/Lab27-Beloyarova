using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;

// Шаг 3
List<int> scores = new List<int> { 80, 90, 70 };
string numbersJson = JsonSerializer.Serialize(scores);

Console.WriteLine(numbersJson);

JsonSerializerOptions options = new JsonSerializerOptions
{
    WriteIndented = true
};
string formattedJson = JsonSerializer.Serialize(scores, options);
Console.WriteLine(formattedJson);

// Шаг 4
string inputJson = "[1,2]";

List<int> restoredScores = JsonSerializer.Deserialize<List<int>>(inputJson) 
    ?? throw new JsonException("Ожидается массив чисел, а не null");

Console.WriteLine(restoredScores.Count);
Console.WriteLine(restoredScores[1]);

// Шаг 5
Dictionary<string, int> resultsExample = new Dictionary<string, int>
{
    {"анна", 80},
    {"борис", 90}
};

string dictionaryJson = JsonSerializer.Serialize(
    resultsExample, new JsonSerializerOptions { WriteIndented = true });

Console.WriteLine(dictionaryJson);

Dictionary<string, int> restoredResult =
    JsonSerializer.Deserialize<Dictionary<string, int>>(dictionaryJson)
    ?? throw new JsonException("Ожидается объект результатов");

Console.WriteLine(restoredResult["анна"]);

// Найдите ошибку
string correctJson = JsonSerializer.Serialize(resultsExample,
    new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(correctJson);

Dictionary<string, int> check =
    JsonSerializer.Deserialize<Dictionary<string, int>>(correctJson)
    ?? throw new JsonException("Ожидается объект");

Console.WriteLine($"Восстановлено пар: {check.Count}");
Console.WriteLine($"анна: {check["анна"]}");
Console.WriteLine($"борис: {check["борис"]}");

// Шаг 6
void SaveResults(string path, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string path)
{
    string json = File.ReadAllText(path, Encoding.UTF8);
    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");
    foreach (KeyValuePair<string, int> entry in results)
    {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100)
        {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        }
    }
    return results;
}

string examplePath = Path.Combine("data", "example-results.json");
Directory.CreateDirectory("data");

SaveResults(examplePath, resultsExample);
Dictionary<string, int> fromFile = LoadResults(examplePath);

Console.WriteLine($"Пар восстановлено: {fromFile.Count}");
Console.WriteLine($"анна: {fromFile["анна"]}");

// Шаг 7
string path = Path.Combine("data", "damaged-example.json");
Dictionary<string, int> loaded;
try
{
    loaded = LoadResults(path);
}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: журнал не изменён");
    return;
}
SaveResults(path, loaded);