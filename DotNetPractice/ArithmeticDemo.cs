// arithmetic.cs - C# version of arithmetic.py: a static utility class.
namespace DotNetPractice;

public static class ArithmeticDemo
{
    public static void Run(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;   // so that the infinity sign prints
        Console.WriteLine($"10 + 4 = {Arithmetic.Add(10, 4)}");
        Console.WriteLine($"10 - 4 = {Arithmetic.Subtract(10, 4)}");
        Console.WriteLine($"10 * 4 = {Arithmetic.Multiply(10, 4)}");
        Console.WriteLine($"10 / 4 = {Arithmetic.Divide(10, 4)}");
        // Unlike Python, dividing a double by zero does not throw in C#.
        Console.WriteLine($"10 / 0 = {Arithmetic.Divide(10, 0)}");
    }

    static class Arithmetic
    {
        public static double Add(double a, double b) => a + b;
        public static double Subtract(double a, double b) => a - b;
        public static double Multiply(double a, double b) => a * b;
        public static double Divide(double a, double b) => a / b;
    }
}
