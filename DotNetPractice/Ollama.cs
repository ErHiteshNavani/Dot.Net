using OllamaSharp;
using OllamaSharp.Models;

namespace DotNetPractice;

// Gets embeddings from Ollama with the OllamaSharp library.
// One client is created on first use, shared by all programs, and disposed when the application ends.
public static class Ollama
{
	// Embedding model; set the EMBED_MODEL environment variable to use another one.
	public static readonly string EmbedModel = Environment.GetEnvironmentVariable("EMBED_MODEL") ?? "nomic-embed-text";

	// The shared client; Lazy creates it only when the first embedding is asked for.
	static readonly Lazy<OllamaApiClient> Client = new(() => new OllamaApiClient(new Uri("http://localhost:11434"), EmbedModel));

	public static async Task<float[]> EmbedAsync(string text) =>
		(await EmbedAsync([text]))[0];

	// All texts are sent in one request.
	public static async Task<float[][]> EmbedAsync(IEnumerable<string> texts)
	{
		var response = await Client.Value.EmbedAsync(new EmbedRequest { Model = EmbedModel, Input = [.. texts] });
		return [.. response.Embeddings];
	}

	public static void Dispose()
	{
		if (Client.IsValueCreated)
			Client.Value.Dispose();
	}
}
