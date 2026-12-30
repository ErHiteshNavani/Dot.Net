// 3_sentenceVectorStores.cs - stores sentences and their vectors in two offline stores and searches them.
// The Python version uses Qdrant, Chroma, FAISS and LanceDB; here a JSON file and SQLite show the same idea
// behind one interface.
// Needs an embedding model in Ollama:  ollama pull all-minilm
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace DotNetPractice;

public static class SentenceVectorStores
{
    public static async Task RunAsync(string[] args)
    {
        var folder = Path.Combine(Paths.Root, "Data");
        Directory.CreateDirectory(folder);

        IVectorStore[] stores = [new JsonStore(Path.Combine(folder, "sentences.json")), new SqliteStore(Path.Combine(folder, "sentences.db"))];

        while (true)
        {
            Console.Write("\nType a sentence, S = search, L = list, C = clear, Q = quit: ");
            var text = Console.ReadLine()?.Trim();
            if (text is null || text.ToUpper() == "Q") break;
            if (text == "") continue;

            switch (text.ToUpper())
            {
                case "L":
                    foreach (var store in stores)
                    {
                        Console.WriteLine($"=== {store.Name}");
                        foreach (var e in store.All())
                            Console.WriteLine($"  \"{e.Sentence}\" first numbers: {string.Join(", ", e.Vector.Take(5).Select(v => v.ToString("F4")))}");
                    }
                    break;
                case "S":
                    Console.Write("Search for: ");
                    var query = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(query)) break;
                    Console.WriteLine("Score range -1 to 1: 1 = same meaning, 0 = unrelated, -1 = opposite");
                        var wanted = await Ollama.EmbedAsync(query);
                    foreach (var store in stores)
                    {
                        Console.WriteLine($"=== {store.Name}");
                        foreach (var hit in store.All().Select(e => (e.Sentence, Score: Dot(e.Vector, wanted))).OrderByDescending(h => h.Score).Take(3))
                            Console.WriteLine($"  {hit.Score:F4}  {hit.Sentence}");
                    }
                    break;
                case "C":
                    Console.Write("Type YES to delete everything: ");
                    if (Console.ReadLine()?.Trim().ToUpper() == "YES")
                        foreach (var store in stores) store.Clear();
                    break;
                default:
                    var entry = new Entry(text, await Ollama.EmbedAsync(text));
                    foreach (var store in stores)
                    {
                        store.Add(entry);
                        Console.WriteLine($"  stored in {store.Name} ({store.All().Count} in total)");
                    }
                    break;
            }
        }

        // The vectors have length 1, so the dot product is the cosine similarity.
        static double Dot(float[] x, float[] y) => x.Zip(y, (p, q) => (double)p * q).Sum();
    }

    record Entry(string Sentence, float[] Vector);

    interface IVectorStore
    {
        string Name { get; }
        void Add(Entry entry);
        List<Entry> All();
        void Clear();
    }

    class JsonStore(string path) : IVectorStore
    {
        public string Name => "JSON file";
        public List<Entry> All() => File.Exists(path) ? JsonSerializer.Deserialize<List<Entry>>(File.ReadAllText(path))! : [];
        public void Add(Entry entry) => File.WriteAllText(path, JsonSerializer.Serialize(All().Append(entry)));
        public void Clear() => File.Delete(path);
    }

    class SqliteStore : IVectorStore
    {
        readonly string connectionString;
        public string Name => "SQLite";

        public SqliteStore(string path)
        {
            connectionString = $"Data Source={path}";
            Execute("CREATE TABLE IF NOT EXISTS entry (sentence TEXT, vector TEXT)");
        }

        public void Add(Entry entry) =>
            Execute("INSERT INTO entry VALUES ($s, $v)", ("$s", entry.Sentence), ("$v", JsonSerializer.Serialize(entry.Vector)));

        public void Clear() => Execute("DELETE FROM entry");

        public List<Entry> All()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT sentence, vector FROM entry";
            using var reader = command.ExecuteReader();
            var list = new List<Entry>();
            while (reader.Read())
                list.Add(new Entry(reader.GetString(0), JsonSerializer.Deserialize<float[]>(reader.GetString(1))!));
            return list;
        }

        void Execute(string sql, params (string Name, object Value)[] parameters)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = sql;
            foreach (var p in parameters) command.Parameters.AddWithValue(p.Name, p.Value);
            command.ExecuteNonQuery();
        }
    }
}
