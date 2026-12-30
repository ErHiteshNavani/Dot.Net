// view_index.cs - prints what 4_basicChatbot.cs stored in Data/index.json.
using System.Text.Json;

namespace DotNetPractice;

public static class ViewIndex
{
    public static void Run(string[] args)
    {
        var path = Path.Combine(Paths.Root, "Data", "index.json");
        if (!File.Exists(path)) { Console.WriteLine("Run program 4 first."); return; }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var limit = args.Length > 0 ? int.Parse(args[0]) : 5;
        Console.WriteLine($"Chunks stored: {document.RootElement.GetArrayLength()}");
        foreach (var chunk in document.RootElement.EnumerateArray().Take(limit))
        {
            var vector = chunk.GetProperty("Vector");
            Console.WriteLine($"\n{chunk.GetProperty("Header").GetString()}");
            Console.WriteLine(chunk.GetProperty("Text").GetString());
            Console.WriteLine($"vector: {vector.GetArrayLength()} numbers, first 5: {string.Join(", ", vector.EnumerateArray().Take(5))}");
        }
    }
}
