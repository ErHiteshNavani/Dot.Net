// main.cs - C# version of main.py: classes, inheritance, reference types vs value types.
namespace DotNetPractice;

public static class Basics
{
    public static void Run(string[] args)
    {
        var child = new Child("Example");
        child.Name = "Updated Name";                 // property inherited from Parent
        Console.WriteLine(child.Name);

        // A List is a REFERENCE type: b points to the same list as a.
        var a = new List<int> { 1, 2, 3 };
        var b = a;
        b.Add(4);
        Console.WriteLine($"a = {string.Join(", ", a)}");   // 1, 2, 3, 4
        Console.WriteLine($"b = {string.Join(", ", b)}");   // 1, 2, 3, 4

        // A tuple is a VALUE type: d is a copy of c.
        var c = (X: 1, Y: 2, Z: 3);
        var d = c;
        d.X = 99;
        Console.WriteLine($"c = {c}");               // (1, 2, 3)
        Console.WriteLine($"d = {d}");               // (99, 2, 3)
    }

    class Parent(string name)
    {
        public string Name { get; set; } = name;
    }

    class Child(string name) : Parent(name);
}
