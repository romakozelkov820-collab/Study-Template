using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask2;

namespace Study.LabWork2;

public static class Program
{
    private const int StartNumber = 1;
    private const int EndNumber = 10_000;
    private const int ThreadCount = 4;
    private const int MaxParallelThreads = 4;

    public static void Main()
    {
        RunTask1_1();
        RunTask1_2();
    }

    private static void RunTask1_1()
    {
        Console.WriteLine("Лабораторная работа 2");
        Console.WriteLine("Задание 1.1");
        Console.WriteLine();

        IPrimeCounter[] counters =
        {
            new MonitorService(),
            new MutexService(),
            new SemaphoreService()
        };

        foreach (IPrimeCounter counter in counters)
        {
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine(counter.GetVersionName());
            Console.WriteLine("------------------------------------------------------------");

            var result = counter.CountPrimes(StartNumber, EndNumber, ThreadCount);

            Console.WriteLine();
            Console.WriteLine(result);
            Console.WriteLine();
        }
    }

    private static void RunTask1_2()
    {
        Console.WriteLine("============================================================");
        Console.WriteLine("Лабораторная работа 2");
        Console.WriteLine("Задание 1.2");
        Console.WriteLine("============================================================");
        Console.WriteLine();

        var processor = new NumberSetProcessor();
        processor.Process(MaxParallelThreads);

        var result = processor.GetResult();

        foreach (var item in result.Results)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
        Console.WriteLine($"Общий итог по всем наборам: {result.TotalSum}");
        Console.WriteLine($"Время выполнения: {result.ExecutionTime.TotalMilliseconds:F2} мс");
    }
}
