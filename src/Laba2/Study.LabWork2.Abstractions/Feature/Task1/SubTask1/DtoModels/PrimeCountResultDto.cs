namespace Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

public sealed record PrimeCountResultDto
{
    public string SynchronizationType { get; init; } = string.Empty;

    public int PrimeCount { get; init; }

    public int ThreadCount { get; init; }

    public TimeSpan ExecutionTime { get; init; }

    public IReadOnlyList<int> FoundPrimes { get; init; } = Array.Empty<int>();

    public override string ToString()
    {
        return $"Тип синхронизации: {SynchronizationType}{Environment.NewLine}" +
               $"Количество потоков: {ThreadCount}{Environment.NewLine}" +
               $"Общее количество простых чисел: {PrimeCount}{Environment.NewLine}" +
               $"Время выполнения: {ExecutionTime.TotalMilliseconds:F2} мс";
    }
}
