// 10_transformer.cs - ask a chat model a question about a given context.
// Needs the GEMINI_API_KEY environment variable.
namespace DotNetPractice;

public static class Transformer
{
    public static async Task RunAsync(string[] args)
    {
        var context = "Unlike older recurrent networks that process text sequentially, transformers process all tokens in parallel.";
        Console.WriteLine($"Context : {context}");
        Console.Write("Question (Enter = How do transformers process tokens?): ");
        var question = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(question)) question = "How do transformers process tokens?";

        var answer = await Gemini.AskAsync($"Answer in one sentence using only the context.\n\nContext: {context}\nQuestion: {question}");
        Console.WriteLine($"Answer  : {answer}");
    }
}
