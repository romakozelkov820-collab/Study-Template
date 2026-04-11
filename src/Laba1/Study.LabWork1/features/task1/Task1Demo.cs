using System;

namespace Study.LabWork1.Features.Task1;

public static class Task1Demo
{
    public static void Run()
    {
        var first = new MySet<int>(new[] { 1, 2, 2, 3, 4 });
        var second = new MySet<int>(new[] { 3, 4, 5, 6 });

        Console.WriteLine("Task 1. MySet<T>");
        Console.WriteLine($"A = {first}");
        Console.WriteLine($"B = {second}");
        Console.WriteLine($"A | B = {first | second}");
        Console.WriteLine($"A - B = {first - second}");
        Console.WriteLine($"A & B = {first & second}");
        Console.WriteLine($"A / B = {first / second}");
        Console.WriteLine($"A == B -> {first == second}");
        Console.WriteLine($"A != B -> {first != second}");
        Console.WriteLine();
    }
}
