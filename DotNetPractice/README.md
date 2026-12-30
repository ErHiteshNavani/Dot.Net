# DotNetPractice

A console application with C# versions of the programs in `PythonPractice`. `Program.Main` shows a menu; type a number to run a program.

```powershell
dotnet run --project C:\Source\ErHitNavGit\Dot.Net\DotNetPractice
```

Or open `DotNetPractice.slnx` in Visual Studio and press F5.

Chat answers (programs 4, 6 and 10) come from Google Gemini through Google's .NET library. Set the `GEMINI_API_KEY` environment variable first; the questions and the matching seed-file text are sent to Google.

Embeddings (programs 1-4, 6 and 7) come from the `ollama` command line program with the `all-minilm` model.

Program 11 predicts the next word by counting words in the seed files.
