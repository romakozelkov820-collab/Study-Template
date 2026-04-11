using System;

namespace Study.LabWork1.Features.Task2;

internal static class Task2Demo
{
    public static void Run()
    {
        var document = new Document();

        document.AddElement(new Paragraph("Это абзац документа."));
        document.AddElement(new ImageElement("https://example.com/image.png", "Пример изображения"));
        document.AddElement(new TableElement(new[]
        {
            new[] { "Имя", "Возраст" },
            new[] { "Роман", "20" },
            new[] { "Анна", "19" }
        }));

        Console.WriteLine("Task 2. Visitor");
        Console.WriteLine("HTML:");
        Console.WriteLine(document.Export(new HtmlVisitor()));
        Console.WriteLine();

        Console.WriteLine("Markdown:");
        Console.WriteLine(document.Export(new MarkdownVisitor()));
        Console.WriteLine();
    }
}

