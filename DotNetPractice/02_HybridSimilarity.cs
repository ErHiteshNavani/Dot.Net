// 2_hybridSimilarity.cs - dense (meaning) + sparse (keyword, BM25) similarity of two sentences.
// Needs an embedding model in Ollama:  ollama pull nomic-embed-text
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DotNetPractice;

public static class HybridSimilarity
{
	public static async Task RunAsync(string[] args)
	{
		const double DenseWeight = 0.5;   // share of the meaning (dense) score in the hybrid score; the keyword score gets the rest
		const double K1 = 1.5;            // BM25: how much a repeated word keeps adding weight (higher = repeats count more)
		const double B = 0.75;            // BM25: how strongly longer sentences are penalised (0 = not at all, 1 = fully)
		var stopWords = "a an and are as at be by for from has have in is it its of on or that the their this to was were which with".Split(' ').ToHashSet();

		while (true)
		{
			Console.Write("\nFirst sentence  (Q to exit): ");
			var first = Console.ReadLine()?.Trim();
			if (first is null || first.ToUpper() == "Q")
				break;
			Console.Write("Second sentence (Q to exit): ");
			var second = Console.ReadLine()?.Trim();
			if (second is null || second.ToUpper() == "Q")
				break;
			if (first == "" || second == "")
				continue;

			// Dense: cosine similarity of the two meaning vectors.
			var vectors = await Ollama.EmbedAsync([first, second]);
			double dense = Math.Max(0, Cosine(
				vectors[0].Select((v, i) => (i, v)).ToDictionary(p => p.i.ToString(), p => (double)p.v),
				vectors[1].Select((v, i) => (i, v)).ToDictionary(p => p.i.ToString(), p => (double)p.v)));

			// Sparse: cosine similarity of the BM25 word weights; only shared words count.
			string[] words1 = Tokenize(first);
			string[] words2 = Tokenize(second);
			double average = Math.Max(1, (words1.Length + words2.Length) / 2.0);
			var weights1 = Weigh(words1, average);
			var weights2 = Weigh(words2, average);
			double sparse = Cosine(weights1, weights2);

			Console.WriteLine($"Shared keywords : {string.Join(", ", weights1.Keys.Intersect(weights2.Keys))}");
			Console.WriteLine($"Dense           : {dense:F4}  (range 0 to 1: 0 = unrelated, 1 = same meaning)");
			Console.WriteLine($"Sparse          : {sparse:F4}  (range 0 to 1: 0 = no shared keywords, 1 = same keywords with same weights)");
			Console.WriteLine($"Hybrid          : {DenseWeight * dense + (1 - DenseWeight) * sparse:F4}  (range 0 to 1: 0 = nothing in common, 1 = identical)");
		}

		string[] Tokenize(string text) =>
			Regex.Matches(text.ToLower(), @"\w+").Select(m => m.Value).Where(w => !stopWords.Contains(w)).ToArray();

		Dictionary<string, double> Weigh(string[] words, double average) =>
			words.GroupBy(w => w).ToDictionary(
				g => g.Key,
				g => g.Count() * (K1 + 1) / (g.Count() + K1 * (1 - B + B * words.Length / average)));

		static double Cosine(Dictionary<string, double> x, Dictionary<string, double> y)
		{
			double dot = x.Where(p => y.ContainsKey(p.Key)).Sum(p => p.Value * y[p.Key]);
			double lengths = Math.Sqrt(x.Values.Sum(v => v * v)) * Math.Sqrt(y.Values.Sum(v => v * v));
			return lengths == 0 ? 0 : dot / lengths;
		}
	}
}
