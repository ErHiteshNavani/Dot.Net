// 11_nextToken.cs - shows the most likely next words, then predicts 10 words one by one.
// The "model" just counts which word follows which in the InputSeedFiles texts, so it needs no other program.
// A real language model does the same job (give probabilities for the next token) with a neural network.
using System.Text.RegularExpressions;

namespace DotNetPractice;

public static class NextToken
{
    public static void Run(string[] args)
    {
        var input = Path.Combine(Paths.Root, "..", "..", "PythonPractice", "InputSeedFiles");

        // Count the words that follow each single word and each pair of words.
        var followers = new Dictionary<string, Dictionary<string, int>>();
        foreach (var file in Directory.GetFiles(input, "*.txt"))
        {
            var words = Words(File.ReadAllText(file));
            for (var i = 1; i < words.Length; i++)
            {
                Count(words[i - 1], words[i]);
                if (i > 1) Count($"{words[i - 2]} {words[i - 1]}", words[i]);
            }
        }

        while (true)
        {
            Console.Write("\nEnter text (or 'exit'): ");
            var text = Console.ReadLine();
            if (text is null || text.Trim().ToLower() == "exit") break;
            var words = Words(text).ToList();
            if (words.Count == 0) continue;

            for (var step = 0; step < 10; step++)
            {
                // Use the last two words if they were seen together, otherwise only the last word.
                if (!(words.Count > 1 && followers.TryGetValue($"{words[^2]} {words[^1]}", out var next))
                    && !followers.TryGetValue(words[^1], out next))
                {
                    Console.WriteLine($"The word '{words[^1]}' is not in the training texts.");
                    break;
                }

                var ranked = next.OrderByDescending(p => p.Value).ToList();
                if (step == 0)
                {
                    Console.WriteLine("Top 5 next words (range 0% to 100%: higher = more likely):");
                    double total = next.Values.Sum();
                    foreach (var (word, count) in ranked.Take(5))
                        Console.WriteLine($"  '{word}'  {count / total:P2}");
                }
                words.Add(ranked[0].Key);       // the prediction becomes part of the input
            }
            Console.WriteLine($"\nContinued text: {string.Join(' ', words)}");
        }

        void Count(string before, string word)
        {
            if (!followers.TryGetValue(before, out var next)) followers[before] = next = [];
            next[word] = next.GetValueOrDefault(word) + 1;
        }

        static string[] Words(string text) => Regex.Matches(text.ToLower(), @"[a-z0-9']+").Select(m => m.Value).ToArray();
    }
}
