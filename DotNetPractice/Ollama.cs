using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace DotNetPractice;

// Talks to the models with the "ollama" command line program:
// the text is written to its console input and the result is read from its console output.
public static class Ollama
{
    public const string ChatModel = "llama3.1:8b";
    public static readonly string EmbedModel = Environment.GetEnvironmentVariable("EMBED_MODEL") ?? "all-minilm";

    public static async Task<string> AskAsync(string prompt) =>
        await RunAsync(prompt, "run", "--nowordwrap", ChatModel);

    // For an embedding model "ollama run" prints the vector as a list of numbers.
    public static async Task<float[]> EmbedAsync(string text) =>
        JsonSerializer.Deserialize<float[]>(await RunAsync(text, "run", EmbedModel))!;

    public static async Task<float[][]> EmbedAsync(IEnumerable<string> texts)
    {
        var vectors = new List<float[]>();
        foreach (var text in texts) vectors.Add(await EmbedAsync(text));
        return [.. vectors];
    }

    static async Task<string> RunAsync(string input, params string[] arguments)
    {
        var utf8 = new UTF8Encoding(false);
        var start = new ProcessStartInfo("ollama", arguments)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = utf8,
            StandardOutputEncoding = utf8,
            StandardErrorEncoding = utf8
        };
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        await process.StandardInput.WriteAsync(input);
        process.StandardInput.Close();
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new InvalidOperationException($"ollama failed: {(await error).Trim()}");
        return (await output).Trim();
    }
}
