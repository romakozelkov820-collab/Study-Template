using Study.LabWork1.Features.Task1;
using Study.LabWork1.Features.Task2;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        Task1Demo.Run();
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2()
    {
        Task2Demo.Run();
    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3()
    {
        Console.WriteLine("Task 3 пока не реализовано.");
    }
}
