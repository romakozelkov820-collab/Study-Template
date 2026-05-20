namespace Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;

public sealed record ProcessingResultDto
{
    public IReadOnlyList<ResultEntryDto> Results { get; init; } = Array.Empty<ResultEntryDto>();

    public int TotalSum { get; init; }

    public TimeSpan ExecutionTime { get; init; }
}
