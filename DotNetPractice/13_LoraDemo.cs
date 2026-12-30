// 13_loraDemo.cs - the idea of LoRA with plain arrays: freeze the big weight matrix W and train only two
// small matrices A and B, so that the model uses W + A x B. (The Python version does this on a real model on a GPU.)
namespace DotNetPractice;

public static class LoraDemo
{
    public static void Run(string[] args)
    {
        const int Size = 64;     // rows and columns of the frozen weight matrix
        const int Rank = 4;      // width of the small LoRA matrices A and B (higher = can learn more, more weights to train)
        const int Epochs = 500;  // how many training rounds are run
        const double LearningRate = 0.02;   // how big each weight update is
        var random = new Random(1);

        // The "pretrained" weights: frozen, never changed below.
        var w = Matrix(Size, Size, () => random.NextDouble() - 0.5);

        // The behaviour we want to teach: W plus a change that can be described with rank 4.
        var wantedA = Matrix(Size, Rank, () => random.NextDouble() - 0.5);
        var wantedB = Matrix(Rank, Size, () => random.NextDouble() - 0.5);

        // LoRA weights: A starts small and random, B starts at zero, so at first the model behaves exactly like W.
        var a = Matrix(Size, Rank, () => (random.NextDouble() - 0.5) * 0.5);
        var b = Matrix(Rank, Size, () => 0);

        Console.WriteLine($"Full matrix: {Size * Size} weights | LoRA trains only {Size * Rank * 2}");

        Console.WriteLine("Loss range 0 upwards (no upper limit): 0 = exact match, higher = more wrong");
        for (var epoch = 1; epoch <= Epochs; epoch++)
        {
            var gradientA = new double[Size, Rank];
            var gradientB = new double[Rank, Size];
            double loss = 0;

            for (var i = 0; i < Size; i++)
                for (var j = 0; j < Size; j++)
                {
                    double model = w[i, j];
                    double target = w[i, j];
                    for (var r = 0; r < Rank; r++)
                    {
                        model += a[i, r] * b[r, j];
                        target += wantedA[i, r] * wantedB[r, j];
                    }
                    var error = model - target;
                    loss += error * error;
                    for (var r = 0; r < Rank; r++)
                    {
                        gradientA[i, r] += error * b[r, j];
                        gradientB[r, j] += error * a[i, r];
                    }
                }

            for (var i = 0; i < Size; i++)
                for (var r = 0; r < Rank; r++)
                {
                    a[i, r] -= LearningRate * gradientA[i, r];
                    b[r, i] -= LearningRate * gradientB[r, i];
                }

            if (epoch == 1 || epoch % 50 == 0) Console.WriteLine($"Epoch {epoch,3}  loss {loss / (Size * Size):F6}");
        }

        static double[,] Matrix(int rows, int columns, Func<double> value)
        {
            var m = new double[rows, columns];
            for (var i = 0; i < rows; i++)
                for (var j = 0; j < columns; j++)
                    m[i, j] = value();
            return m;
        }
    }
}
