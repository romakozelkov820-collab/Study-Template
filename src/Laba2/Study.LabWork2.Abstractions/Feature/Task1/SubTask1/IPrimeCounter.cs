using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Abstractions.Feature.Task1.SubTask1;

public interface IPrimeCounter
{
    PrimeCountResultDto CountPrimes(int start, int end, int threadCount);

    string GetVersionName();
}

public static class PrimeCounterHelper
{
    private static readonly object ConsoleLock = new();

    public static bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number == 2)
        {
            return true;
        }

        if (number % 2 == 0)
        {
            return false;
        }

        for (int divisor = 3; divisor * divisor <= number; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }

    public static List<(int Start, int End)> SplitRange(int start, int end, int threadCount)
    {
        int count = end - start + 1;
        int baseSize = count / threadCount;
        int remainder = count % threadCount;

        var ranges = new List<(int Start, int End)>();
        int currentStart = start;

        for (int i = 0; i < threadCount; i++)
        {
            int size = baseSize;

            if (i < remainder)
            {
                size++;
            }

            int currentEnd = currentStart + size - 1;
            ranges.Add((currentStart, currentEnd));
            currentStart = currentEnd + 1;
        }

        return ranges;
    }

    public static void PrintCheckingNumber(int threadNumber, int number)
    {
        lock (ConsoleLock)
        {
            Console.WriteLine($"Поток {threadNumber}: проверяется число {number}");
        }
    }

    public static void PrintPrimeNumber(int threadNumber, int number)
    {
        lock (ConsoleLock)
        {
            Console.WriteLine($"Поток {threadNumber}: найдено простое число {number}");
        }
    }
}
