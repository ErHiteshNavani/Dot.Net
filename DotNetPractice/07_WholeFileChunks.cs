// 7_wholeFileChunks.cs - one chunk per file, saved to Data/wholeFiles.json, with a menu to work with them.
// Needs an embedding model in Ollama:  ollama pull nomic-embed-text
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DotNetPractice;

public static class WholeFileChunks
{
    public static async Task RunAsync(string[] args)
    {
        var here = Paths.Root;
        var input = Path.Combine(here, "..", "..", "PythonPractice", "InputSeedFiles");
        var store = Path.Combine(here, "Data", "wholeFiles.json");

        var chunks = File.Exists(store) ? JsonSerializer.Deserialize<List<Chunk>>(File.ReadAllText(store))! : await Seed();

        while (true)
        {
            Console.Write($"\n({chunks.Count} chunks) 1 = list, 2 = show one, 3 = search, 4 = delete, 5 = seed again, Q = quit: ");
            var choice = Console.ReadLine()?.Trim().ToUpper();
            if (choice is null or "Q") break;

            if (choice == "1")
                foreach (var c in chunks) Console.WriteLine($"#{c.Number,-3} {c.File} ({c.Text.Length} characters)");
            else if (choice == "2" && Find() is { } shown)
                Console.WriteLine($"{shown.File}\nfirst numbers: {string.Join(", ", shown.Vector.Take(5))}\n\n{shown.Text}");
            else if (choice == "3")
                await Search();
            else if (choice == "4" && Find() is { } doomed)
            {
                Console.Write($"Delete {doomed.File}? Type YES: ");
                if (Console.ReadLine()?.Trim().ToUpper() == "YES") { chunks.Remove(doomed); Save(chunks); }
            }
            else if (choice == "5")
                chunks = await Seed();
        }

        Chunk? Find()
        {
            Console.Write("Chunk number: ");
            var found = int.TryParse(Console.ReadLine(), out var n) ? chunks.Find(c => c.Number == n) : null;
            if (found is null) Console.WriteLine("No such chunk.");
            return found;
        }

        // Dense rank + keyword rank, fused with Reciprocal Rank Fusion.
        async Task Search()
        {
            Console.Write("Search text: ");
            var query = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(query)) return;

            var q = await Ollama.EmbedAsync(query);
            var words = Regex.Matches(query.ToLower(), @"\w{3,}").Select(m => m.Value).Distinct().ToArray();
            var dense = chunks.OrderByDescending(c => c.Vector.Zip(q, (a, b) => a * b).Sum()).ToList();
            var sparse = chunks.Select(c => (c, Hits: words.Sum(w => Regex.Count(c.Text.ToLower(), $@"\b{w}\b"))))
                .Where(p => p.Hits > 0).OrderByDescending(p => p.Hits).Select(p => p.c).ToList();

            Console.WriteLine($"Rank range 1 to {chunks.Count}: 1 = best match, {chunks.Count} = worst; - = no keyword found");
            double Points(List<Chunk> list, Chunk c) => list.IndexOf(c) is var rank and >= 0 ? 1.0 / (61 + rank) : 0;
            foreach (var c in chunks.OrderByDescending(c => Points(dense, c) + Points(sparse, c)).Take(5))
                Console.WriteLine($"#{c.Number} {c.File} | dense rank {dense.IndexOf(c) + 1} | keyword rank {(sparse.Contains(c) ? sparse.IndexOf(c) + 1 : "-")}");
        }

        async Task<List<Chunk>> Seed()
        {
            var files = Directory.GetFiles(input, "*.txt").Where(f => !string.IsNullOrWhiteSpace(File.ReadAllText(f))).Order().ToArray();   // empty files cannot be embedded
            Console.WriteLine($"Seeding {files.Length} files...");
            var texts = files.Select(f => File.ReadAllText(f).Trim()).ToArray();
            var vectors = await Ollama.EmbedAsync(texts);
            var list = files.Select((f, i) => new Chunk(i + 1, Path.GetFileName(f), texts[i], vectors[i])).ToList();
            Save(list);
            return list;
        }

        void Save(List<Chunk> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(store)!);
            File.WriteAllText(store, JsonSerializer.Serialize(list));
        }
    }

    record Chunk(int Number, string File, string Text, float[] Vector);
}
