# DotNetPractice

A console application with C# versions of the programs in `PythonPractice`. `Program.Main` shows a menu; type a number to run a program.

```powershell
dotnet run --project C:\Source\ErHitNavGit\Dot.Net\DotNetPractice
```

Or open `DotNetPractice.slnx` in Visual Studio and press F5.

Chat answers (programs 4, 6 and 10) come from Google Gemini through Google's .NET library. Set the `GEMINI_API_KEY` environment variable first; the questions and the matching seed-file text are sent to Google.

Embeddings (programs 1-4, 6 and 7) come from Ollama's `nomic-embed-text` model through the `OllamaSharp` library, which talks to the local Ollama service. One client is shared and disposed when the application ends.

Program 11 predicts the next word by counting words in the seed files.

Every start deletes the stored sentences and vector indexes in `Data` (`crud.db` is kept).
