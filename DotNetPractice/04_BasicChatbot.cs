// 4_basicChatbot.cs - a small RAG chatbot (Retrieval Augmented Generation).
//   1. Read the .txt files and cut them into chunks (by paragraph, then sentences, with 1 sentence overlap).
//   2. Turn every chunk into a vector and save the index to Data/index.json.
//   3. For a question: dense search + keyword search, fused with Reciprocal Rank Fusion (RRF).
//   4. Send the best chunks and the question to an LLM.
// Needs GEMINI_API_KEY for the answers and an embedding model in Ollama:  ollama pull all-minilm
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DotNetPractice;

public static class BasicChatbot
{
    public static async Task RunAsync(string[] args)
    {
        const int MaxWords = 120, TopK = 4, RrfK = 60;
        var here = Paths.Root;
        var input = Path.Combine(here, "..", "..", "PythonPractice", "InputSeedFiles");

        // 1. Chunking
        var chunks = new List<(string Header, string Text)>();
        foreach (var file in Directory.GetFiles(input, "*.txt").Order())
        {
            var title = Path.GetFileNameWithoutExtension(file);
            var paragraphs = Regex.Split(File.ReadAllText(file).ReplaceLineEndings("\n"), @"\n\s*\n")
                .Where(p => p.Trim() != "" && !p.Contains("====="))
                .ToList();
            for (var section = 0; section < paragraphs.Count; section++)
                foreach (var piece in Split(paragraphs[section].Replace('\n', ' ').Trim()))
                    chunks.Add(($"[Document: {title} | Section {section + 1} of {paragraphs.Count}]", piece));
        }
        Console.WriteLine($"{chunks.Count} chunks. Embedding them...");

        // 2. Index
        var vectors = await Ollama.EmbedAsync(chunks.Select(c => $"{c.Header}\n{c.Text}"));
        var words = chunks.Select(c => Tokenize($"{c.Header} {c.Text}")).ToList();
        Directory.CreateDirectory(Path.Combine(here, "Data"));
        File.WriteAllText(Path.Combine(here, "Data", "index.json"),
            JsonSerializer.Serialize(chunks.Select((c, i) => new { c.Header, c.Text, Vector = vectors[i] })));

        var history = new List<(string Question, string Answer)>();
        while (true)
        {
            Console.Write("\nAsk a question (F = fresh chat, Q = quit): ");
            var question = Console.ReadLine()?.Trim();
            if (question is null || question.ToUpper() == "Q") break;
            if (question == "") continue;
            if (question.ToUpper() == "F") { history.Clear(); Console.WriteLine("History cleared."); continue; }

            var best = await Search(question);
            foreach (var i in best) Console.WriteLine($"  {chunks[i].Header}");

            var context = string.Join("\n\n", best.Select((i, n) => $"[{n + 1}] {chunks[i].Header}\n{chunks[i].Text}"));
            var prompt = "Answer using ONLY the context chunks and cite them like [1].\n" +
                         string.Concat(history.Select(t => $"Earlier question: {t.Question}\nEarlier answer: {t.Answer}\n")) +
                         $"\nContext:\n{context}\n\nQuestion: {question}";
            var answer = await Gemini.AskAsync(prompt);
            history.Add((question, answer));
            Console.WriteLine($"\n{answer}");
        }

        // Groups sentences until the chunk is full; the last sentence is repeated in the next chunk.
        IEnumerable<string> Split(string paragraph)
        {
            var current = new List<string>();
            foreach (var sentence in Regex.Split(paragraph, @"(?<=[.!?])\s+"))
            {
                if (current.Count > 0 && current.Append(sentence).Sum(s => s.Split(' ').Length) > MaxWords)
                {
                    yield return string.Join(' ', current);
                    current = [current[^1]];
                }
                current.Add(sentence);
            }
            yield return string.Join(' ', current);
        }

        static string[] Tokenize(string text) =>
            Regex.Matches(text.ToLower(), @"\w+").Select(m => m.Value).Where(w => w.Length > 2).ToArray();

        // 3. Hybrid search
        async Task<int[]> Search(string question)
        {
            var q = await Ollama.EmbedAsync(question);
            var dense = Enumerable.Range(0, chunks.Count)
                .OrderByDescending(i => vectors[i].Zip(q, (a, b) => a * b).Sum())
                .Take(10);

            var keywords = Tokenize(question).Distinct().ToArray();
            var averageLength = words.Average(w => w.Length);
            double Bm25(int i) => keywords.Sum(k =>
            {
                double count = words[i].Count(w => w == k);
                double found = words.Count(w => w.Contains(k));
                double idf = Math.Log(1 + (words.Count - found + 0.5) / (found + 0.5));
                return idf * count * 2.5 / (count + 1.5 * (0.25 + 0.75 * words[i].Length / averageLength));
            });
            var sparse = Enumerable.Range(0, chunks.Count)
                .Select(i => (i, Score: Bm25(i))).Where(p => p.Score > 0)
                .OrderByDescending(p => p.Score).Select(p => p.i).Take(10);

            // RRF: every list gives a chunk 1 / (RrfK + rank) points.
            var points = new Dictionary<int, double>();
            foreach (var list in new[] { dense, sparse })
                foreach (var (rank, i) in list.Index())
                    points[i] = points.GetValueOrDefault(i) + 1.0 / (RrfK + rank + 1);
            return points.OrderByDescending(p => p.Value).Take(TopK).Select(p => p.Key).ToArray();
        }

    }
}
