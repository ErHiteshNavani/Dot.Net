# DotNetPractice

A console application with C# versions of the programs in `PythonPractice`. `Program.Main` shows a menu; type a number to run a program.

```powershell
dotnet run --project C:\Source\ErHitNavGit\Dot.Net\DotNetPractice
```

Or open `DotNetPractice.slnx` in Visual Studio and press F5.

The code makes no HTTP calls of its own. Programs 1-4, 6, 7 and 10 start the `ollama` command line program and use its console input and output (models `all-minilm` and `llama3.1:8b`).

Program 11 predicts the next word by counting words in the seed files.
