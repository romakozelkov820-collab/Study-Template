using System.Linq;
using System.Text;

namespace Study.LabWork1.Features.Task2;

public sealed class HtmlVisitor : IDocumentVisitor
{
    private readonly StringBuilder _builder = new();

    public void VisitParagraph(Paragraph paragraph)
    {
        _builder.AppendLine($"<p>{paragraph.Text}</p>");
    }

    public void VisitImage(ImageElement image)
    {
        _builder.AppendLine($"<img src=\"{image.Url}\" alt=\"{image.AltText}\" />");
    }

    public void VisitTable(TableElement table)
    {
        _builder.AppendLine("<table>");

        foreach (var row in table.Rows)
        {
            _builder.AppendLine("  <tr>");
            foreach (var cell in row)
            {
                _builder.AppendLine($"    <td>{cell}</td>");
            }

            _builder.AppendLine("  </tr>");
        }

        _builder.AppendLine("</table>");
    }

    public string GetResult() => _builder.ToString().TrimEnd();
}

public sealed class MarkdownVisitor : IDocumentVisitor
{
    private readonly StringBuilder _builder = new();

    public void VisitParagraph(Paragraph paragraph)
    {
        _builder.AppendLine(paragraph.Text);
        _builder.AppendLine();
    }

    public void VisitImage(ImageElement image)
    {
        _builder.AppendLine($"![{image.AltText}]({image.Url})");
        _builder.AppendLine();
    }

    public void VisitTable(TableElement table)
    {
        var header = table.Rows[0];

        _builder.AppendLine("| " + string.Join(" | ", header) + " |");
        _builder.AppendLine("| " + string.Join(" | ", header.Select(_ => "---")) + " |");

        foreach (var row in table.Rows.Skip(1))
        {
            _builder.AppendLine("| " + string.Join(" | ", row) + " |");
        }

        _builder.AppendLine();
    }

    public string GetResult() => _builder.ToString().TrimEnd();
}
