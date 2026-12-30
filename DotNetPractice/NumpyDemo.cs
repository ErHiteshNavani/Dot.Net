// NumpyDemo.cs - C# version of NumpyDemo.py. LINQ does the job of numpy.mean.
namespace DotNetPractice;

public static class NumpyDemo
{
    public static void Run(string[] args)
    {
        int[] speed = [99, 86, 87, 88, 111, 86, 103, 87, 94, 78, 77, 85, 86];
        Console.WriteLine(speed.Average());
    }
}
