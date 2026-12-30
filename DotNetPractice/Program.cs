namespace DotNetPractice;

// The start point of the application: shows the options and runs the chosen program.
public static class Program
{
    public static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ClearSeedData();

        try
        {
            while (true)
            {
                Console.WriteLine("""

                    Type 1  for SentenceSimilarity
                    Type 2  for HybridSimilarity
                    Type 3  for SentenceVectorStores
                    Type 4  for BasicChatbot
                    Type 5  for SemanticKernelEg
                    Type 6  for ExtensionsAIChatbot
                    Type 7  for WholeFileChunks
                    Type 8  for SqliteCrud
                    Type 9  for AsyncCrud
                    Type 10 for Transformer
                    Type 11 for NextToken
                    Type 12 for TrainModel
                    Type 13 for LoraDemo
                    Type 14 for QloraDemo
                    Type 15 for Basics
                    Type 16 for ArithmeticDemo
                    Type 17 for NumpyDemo
                    Type 18 for ViewIndex
                    Type Q  to quit
                    """);
                Console.Write("Your choice: ");
                var choice = Console.ReadLine()?.Trim().ToUpper();
                if (choice is null or "Q") break;

                try
                {
                    switch (choice)
                    {
                        case "1": await SentenceSimilarity.RunAsync([]); break;
                        case "2": await HybridSimilarity.RunAsync([]); break;
                        case "3": await SentenceVectorStores.RunAsync([]); break;
                        case "4": await BasicChatbot.RunAsync([]); break;
                        case "5": SemanticKernelEg.Run([]); break;
                        case "6": await ExtensionsAIChatbot.RunAsync([]); break;
                        case "7": await WholeFileChunks.RunAsync([]); break;
                        case "8": SqliteCrud.Run([]); break;
                        case "9": await AsyncCrud.RunAsync([]); break;
                        case "10": await Transformer.RunAsync([]); break;
                        case "11": NextToken.Run([]); break;
                        case "12": TrainModel.Run([]); break;
                        case "13": LoraDemo.Run([]); break;
                        case "14": QloraDemo.Run([]); break;
                        case "15": Basics.Run([]); break;
                        case "16": ArithmeticDemo.Run([]); break;
                        case "17": NumpyDemo.Run([]); break;
                        case "18": ViewIndex.Run([]); break;
                        default: Console.WriteLine("Please type a number from 1 to 18, or Q."); break;
                    }
                }
                catch (Exception error)
                {
                    Console.WriteLine($"Failed: {error.Message}");
                }
            }
        }
        finally
        {
            Ollama.Dispose();   // closes the shared client
        }
    }

    // Deletes what earlier runs stored (sentences and vector indexes), so every start is clean.
    // crud.db is kept: it holds the records you typed in program 8, not seed data.
    static void ClearSeedData()
    {
        var data = Path.Combine(Paths.Root, "Data");
        if (!Directory.Exists(data))
            return;
        foreach (var file in Directory.GetFiles(data, "*.json").Append(Path.Combine(data, "sentences.db")))
            File.Delete(file);   // no error if the file is not there
    }
}
