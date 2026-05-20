namespace Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;

public sealed record ResultEntryDto
{
    public int SetNumber { get; init; }

    public int Sum { get; init; }

    public int ThreadId { get; init; }

    public override string ToString()
    {
        return $"Набор {SetNumber}: сумма = {Sum}, поток = {ThreadId}";
    }
}
