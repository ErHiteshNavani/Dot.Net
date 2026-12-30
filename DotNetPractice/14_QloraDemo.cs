// 14_qloraDemo.cs - the idea of QLoRA: store the frozen weights in 4 bits each, then train small LoRA
// matrices on top, which also corrects part of the rounding error.
namespace DotNetPractice;

public static class QloraDemo
{
    public static void Run(string[] args)
    {
        const int Size = 64;     // rows and columns of the frozen weight matrix
        const int Rank = 8;      // width of the small LoRA matrices A and B (higher = can learn more, more weights to train)
        const int Epochs = 500;  // how many training rounds are run
        const double LearningRate = 0.02;   // how big each weight update is
        var random = new Random(1);

        var original = Matrix(Size, Size, () => random.NextDouble() - 0.5);

        // 4 bits can hold 16 levels (-8..7). Each weight is stored as a level number; one shared scale turns it back.
        var scale = original.Cast<double>().Max(Math.Abs) / 7;
        var levels = new sbyte[Size, Size];
        for (var i = 0; i < Size; i++)
            for (var j = 0; j < Size; j++)
                levels[i, j] = (sbyte)Math.Clamp(Math.Round(original[i, j] / scale), -8, 7);

        Console.WriteLine($"32-bit weights: {Size * Size * 4} bytes | 4-bit weights: {Size * Size / 2} bytes");

        var a = Matrix(Size, Rank, () => (random.NextDouble() - 0.5) * 0.2);
        var b = Matrix(Rank, Size, () => 0);

        Console.WriteLine("Loss range 0 upwards (no upper limit): 0 = exact match, higher = more wrong");
        for (var epoch = 1; epoch <= Epochs; epoch++)
        {
            var gradientA = new double[Size, Rank];
            var gradientB = new double[Rank, Size];
            double loss = 0;

            for (var i = 0; i < Size; i++)
                for (var j = 0; j < Size; j++)
                {
                    var model = levels[i, j] * scale;               // de-quantised frozen weight
                    for (var r = 0; r < Rank; r++) model += a[i, r] * b[r, j];
                    var error = model - original[i, j];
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
                    a[i, r] -= LearningRate * gradientA[i, r] * 5;
                    b[r, i] -= LearningRate * gradientB[r, i] * 5;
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
