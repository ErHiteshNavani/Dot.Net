// 12_trainModel.cs - training loop from scratch: ask, train on question/answer pairs, ask again.
// The Python version fine-tunes a real transformer. This is a TOY model (one table of weights, no transformer)
// so that you can see every step: predict -> measure the loss -> adjust the weights.
namespace DotNetPractice;

public static class TrainModel
{
    public static void Run(string[] args)
    {
        const int Epochs = 30;             // maximum passes over the examples
        const double LearningRate = 0.5;   // how big each weight update is
        const double TargetLoss = 0.05;    // stop early below this loss

        var weights = new Dictionary<(string Feature, string Word), double>();
        var vocabulary = new List<string> { "<end>" };
        var examples = new List<(string Question, string Answer)>();

        while (true)
        {
            Console.Write("\nAsk a question (or 'exit'): ");
            var question = Console.ReadLine()?.Trim();
            if (question is null || question.ToLower() == "exit") break;
            if (question == "") continue;
            Console.WriteLine($"Answer: {Answer(question)}");

            Console.WriteLine("Enter training pairs, empty question to start training.");
            while (true)
            {
                Console.Write("  Question: ");
                var q = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(q)) break;
                Console.Write("  Answer:   ");
                var a = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(a)) examples.Add((q, a));
            }
            if (examples.Count > 0) Train();
        }

        static string[] Words(string text) => text.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // What the model looks at when it predicts the next word.
        static string[] Features(string question, string previous, int position) =>
            [.. Words(question).Select(w => $"q:{w}"), $"prev:{previous}", $"pos:{position}"];

        // Softmax turns the scores of all words into probabilities.
        double[] Probabilities(string[] features)
        {
            var scores = vocabulary.Select(word => features.Sum(f => weights.GetValueOrDefault((f, word)))).ToArray();
            var max = scores.Max();
            var exp = scores.Select(s => Math.Exp(s - max)).ToArray();
            var total = exp.Sum();
            return exp.Select(e => e / total).ToArray();
        }

        string Answer(string question)
        {
            var answer = new List<string>();
            var previous = "<start>";
            while (answer.Count < 30)
            {
                var p = Probabilities(Features(question, previous, answer.Count));
                previous = vocabulary[Array.IndexOf(p, p.Max())];
                if (previous == "<end>") break;
                answer.Add(previous);
            }
            return answer.Count == 0 ? "(I don't know yet)" : string.Join(' ', answer);
        }

        void Train()
        {
            vocabulary = vocabulary.Union(examples.SelectMany(e => Words(e.Answer))).ToList();
            Console.WriteLine("  Loss range 0 upwards (no upper limit): 0 = perfect, higher = more wrong");
            for (var epoch = 1; epoch <= Epochs; epoch++)
            {
                double total = 0;
                var count = 0;
                foreach (var (question, answer) in examples)
                {
                    var previous = "<start>";
                    foreach (var (position, target) in Words(answer).Append("<end>").Index())
                    {
                        var features = Features(question, previous, position);
                        var p = Probabilities(features);
                        var correct = vocabulary.IndexOf(target);
                        total += -Math.Log(p[correct]);                   // loss: how wrong the model is
                        count++;

                        for (var i = 0; i < vocabulary.Count; i++)
                        {
                            var gradient = p[i] - (i == correct ? 1 : 0); // which way to move
                            foreach (var f in features)
                                weights[(f, vocabulary[i])] = weights.GetValueOrDefault((f, vocabulary[i])) - LearningRate * gradient / features.Length;
                        }
                        previous = target;
                    }
                }
                Console.WriteLine($"  Epoch {epoch,2}  loss {total / count:F4}");
                if (total / count < TargetLoss) break;
            }
        }
    }
}
