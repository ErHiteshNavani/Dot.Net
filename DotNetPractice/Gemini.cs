using Google.GenAI;

namespace DotNetPractice;

// Asks Google Gemini, using Google's own .NET library (as the Python version does with google-genai).
// The API key is read from the environment variable GEMINI_API_KEY (or GOOGLE_API_KEY); it is never stored in the code.
public static class Gemini
{
    // Gemini model that writes the chat answers (programs 4, 6 and 10).
    public const string Model = "gemini-3.5-flash-lite";

    public static async Task<string> AskAsync(string prompt)
    {
        var key = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? Environment.GetEnvironmentVariable("GOOGLE_API_KEY");
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("Set the GEMINI_API_KEY environment variable, then restart the application.");

        var client = new Client(apiKey: key);
        var response = await client.Models.GenerateContentAsync(model: Model, contents: prompt);
        var parts = response.Candidates?.FirstOrDefault()?.Content?.Parts;
        return parts is null ? "(Gemini returned no text)" : string.Concat(parts.Select(p => p.Text)).Trim();
    }
}
