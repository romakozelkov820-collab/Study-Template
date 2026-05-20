using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

public sealed class SemaphoreService : IPrimeCounter
{
    private readonly Semaphore _semaphore = new(1, 1);

    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        int primeCount = 0;
        var foundPrimes = new List<int>();
        var ranges = PrimeCounterHelper.SplitRange(start, end, threadCount);
        var threads = new List<Thread>();

        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < ranges.Count; i++)
        {
            int threadNumber = i + 1;
            int rangeStart = ranges[i].Start;
            int rangeEnd = ranges[i].End;

            var thread = new Thread(() =>
            {
                for (int number = rangeStart; number <= rangeEnd; number++)
                {
                    PrimeCounterHelper.PrintCheckingNumber(threadNumber, number);

                    if (PrimeCounterHelper.IsPrime(number))
                    {
                        _semaphore.WaitOne();

                        try
                        {
                            primeCount++;
                            foundPrimes.Add(number);
                        }
                        finally
                        {
                            _semaphore.Release();
                        }

                        PrimeCounterHelper.PrintPrimeNumber(threadNumber, number);
                    }
                }
            });

            threads.Add(thread);
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        stopwatch.Stop();

        return new PrimeCountResultDto
        {
            SynchronizationType = GetVersionName(),
            PrimeCount = primeCount,
            ThreadCount = threadCount,
            ExecutionTime = stopwatch.Elapsed,
            FoundPrimes = foundPrimes.OrderBy(number => number).ToArray()
        };
    }

    public string GetVersionName()
    {
        return "Версия 3. Semaphore";
    }
}
