// 6_basicChatbotExtensionsAI.cs - the chatbot of 4 built with a library, as 6 does with LangChain.
// Microsoft.Extensions.AI gives common interfaces (IChatClient, IEmbeddingGenerator). The two small classes at the
// bottom implement them (Ollama for embeddings, Gemini for chat), so another provider can be swapped in without other changes.
// Needs GEMINI_API_KEY for the answers and nomic-embed-text in Ollama.
using Microsoft.Extensions.AI;

namespace DotNetPractice;

public static class ExtensionsAIChatbot
{
    public static async Task RunAsync(string[] args)
    {
        IEmbeddingGenerator<string, Embedding<float>> embedder = new OllamaEmbedder();
        IChatClient chat = new GeminiChat();

        var input = Path.Combine(Paths.Root, "..", "..", "PythonPractice", "InputSeedFiles");
        var chunks = Directory.GetFiles(input, "*.txt")
            .SelectMany(f => File.ReadAllText(f).ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Where(p => !p.Contains("====="))
                .Select(p => $"[{Path.GetFileNameWithoutExtension(f)}] {p}"))
            .ToList();

        Console.WriteLine($"Embedding {chunks.Count} chunks...");
        var index = await embedder.GenerateAsync(chunks);

        var messages = new List<ChatMessage> { new(ChatRole.System, "Answer using only the given context. If it is not there, say so.") };
        while (true)
        {
            Console.Write("\nAsk a question (F = fresh chat, Q = quit): ");
            var question = Console.ReadLine()?.Trim();
            if (question is null || question.ToUpper() == "Q") break;
            if (question == "") continue;
            if (question.ToUpper() == "F") { messages.RemoveRange(1, messages.Count - 1); continue; }

            var q = (await embedder.GenerateAsync([question]))[0].Vector.ToArray();
            var context = chunks
                .Select((text, i) => (text, Score: index[i].Vector.ToArray().Zip(q, (a, b) => a * b).Sum()))
                .OrderByDescending(p => p.Score).Take(4).Select(p => p.text);

            messages.Add(new(ChatRole.User, $"Context:\n{string.Join("\n\n", context)}\n\nQuestion: {question}"));
            var response = await chat.GetResponseAsync(messages);
            messages.AddMessages(response);
            Console.WriteLine($"\n{response.Text}");
        }
    }

    class OllamaEmbedder : IEmbeddingGenerator<string, Embedding<float>>
    {
        public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
            IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default) =>
            new((await Ollama.EmbedAsync(values)).Select(v => new Embedding<float>(v)));

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    class GeminiChat : IChatClient
    {
        // Gemini.AskAsync takes one text, so the whole conversation is written into it.
        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var prompt = string.Join("\n\n", messages.Select(m => $"{m.Role}: {m.Text}")) + "\n\nassistant:";
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, await Gemini.AskAsync(prompt)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }
}
