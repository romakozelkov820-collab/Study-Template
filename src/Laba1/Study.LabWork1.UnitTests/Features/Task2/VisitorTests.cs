using Microsoft.VisualStudio.TestTools.UnitTesting;
using Study.LabWork1.Features.Task2;

using MsStringAssert = Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert;
using DocumentModel = Study.LabWork1.Features.Task2.Document;

namespace Study.LabWork1.UnitTests.Features.Task2;

[TestClass]
public class VisitorTests
{
    [TestMethod]
    public void HtmlVisitor_ShouldExportAllElements()
    {
        var document = CreateDocument();

        var result = document.Export(new HtmlVisitor());

        MsStringAssert.Contains(result, "<p>Первый абзац</p>");
        MsStringAssert.Contains(result, "<img src=\"https://example.com/photo.png\" alt=\"Фото\" />");
        MsStringAssert.Contains(result, "<table>");
        MsStringAssert.Contains(result, "<td>Роман</td>");
    }

    [TestMethod]
    public void MarkdownVisitor_ShouldExportAllElements()
    {
        var document = CreateDocument();

        var result = document.Export(new MarkdownVisitor());

        MsStringAssert.Contains(result, "Первый абзац");
        MsStringAssert.Contains(result, "![Фото](https://example.com/photo.png)");
        MsStringAssert.Contains(result, "| Имя | Возраст |");
        MsStringAssert.Contains(result, "| Роман | 19 |");
    }

    private static DocumentModel CreateDocument()
    {
        var document = new DocumentModel();
        document.AddElement(new Paragraph("Первый абзац"));
        document.AddElement(new ImageElement("https://example.com/photo.png", "Фото"));
        document.AddElement(new TableElement(new[]
        {
            new[] { "Имя", "Возраст" },
            new[] { "Роман", "19" }
        }));

        return document;
    }
}
