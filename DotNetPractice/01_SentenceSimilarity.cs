// 1_sentenceSimilarity.cs - turns two sentences into vectors and shows how close they are.
// Needs an embedding model in Ollama:  ollama pull nomic-embed-text
namespace DotNetPractice;

public static class SentenceSimilarity
{
	public static async Task RunAsync(string[] args)
	{

		while (true)
		{
			var first = Ask("\nFirst sentence  (Q to exit): ");
			if (first is null)
				break;
			var second = Ask("Second sentence (Q to exit): ");
			if (second is null)
				break;

			var vectors = await Ollama.EmbedAsync([first, second]);
			float[] x = vectors[0];
			float[] y = vectors[1];

			double dot = x.Zip(y, (p, q) => (double)p * q).Sum();
			double cosine = dot / (Length(x) * Length(y));
			double euclidean = Math.Sqrt(x.Zip(y, (p, q) => Math.Pow(p - q, 2)).Sum());
			double manhattan = x.Zip(y, (p, q) => Math.Abs((double)p - q)).Sum();

			Console.WriteLine($"Vector size        : {x.Length}");
			Console.WriteLine($"Cosine similarity  : {cosine:F4}  (range -1 to 1: 1 = same meaning, 0 = unrelated, -1 = opposite)");
			Console.WriteLine($"Angle              : {Math.Acos(Math.Clamp(cosine, -1, 1)) * 180 / Math.PI:F2} degrees (range 0 to 180: 0 = same meaning, 90 = unrelated, 180 = opposite)");
			Console.WriteLine($"Dot product        : {dot:F4}  (range -1 to 1: 1 = same meaning, 0 = unrelated, -1 = opposite)");
			Console.WriteLine($"Euclidean distance : {euclidean:F4}  (range 0 to 2: 0 = identical, 1.41 = unrelated, 2 = opposite)");
			Console.WriteLine($"Manhattan distance : {manhattan:F4}  (range 0 to {2 * Math.Sqrt(x.Length):F1}: 0 = identical, higher = less similar)");
		}

		static double Length(float[] v) => Math.Sqrt(v.Sum(n => (double)n * n));

		static string? Ask(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				var text = Console.ReadLine()?.Trim();
				if (text is null || text.Equals("Q", StringComparison.OrdinalIgnoreCase))
					return null;
				if (text.Length > 0)
					return text;
			}
		}
	}
}
