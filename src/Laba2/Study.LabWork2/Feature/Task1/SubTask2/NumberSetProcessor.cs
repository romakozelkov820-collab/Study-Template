using Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;

namespace Study.LabWork2.Abstractions.Feature.Task1.SubTask2;

public interface INumberSetProcessor
{
    void Process();

    void Process(int maxParallelThreads);

    ProcessingResultDto GetResult();
}
