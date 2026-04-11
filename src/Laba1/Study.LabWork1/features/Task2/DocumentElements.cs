using System;
using System.Collections.Generic;
using System.Linq;

namespace Study.LabWork1.Features.Task2;

public interface IDocumentElement
{
    void Accept(IDocumentVisitor visitor);
}

public interface IDocumentVisitor
{
    void VisitParagraph(Paragraph paragraph);
    void VisitImage(ImageElement image);
    void VisitTable(TableElement table);
    string GetResult();
}

public sealed class Paragraph : IDocumentElement
{
    public string Text { get; }

    public Paragraph(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    public void Accept(IDocumentVisitor visitor)
    {
        if (visitor is null)
            throw new ArgumentNullException(nameof(visitor));

        visitor.VisitParagraph(this);
    }
}

public sealed class ImageElement : IDocumentElement
{
    public string Url { get; }
    public string AltText { get; }

    public ImageElement(string url, string altText)
    {
        Url = url ?? throw new ArgumentNullException(nameof(url));
        AltText = altText ?? throw new ArgumentNullException(nameof(altText));
    }

    public void Accept(IDocumentVisitor visitor)
    {
        if (visitor is null)
            throw new ArgumentNullException(nameof(visitor));

        visitor.VisitImage(this);
    }
}

public sealed class TableElement : IDocumentElement
{
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

    public TableElement(IEnumerable<IEnumerable<string>> rows)
    {
        if (rows is null)
            throw new ArgumentNullException(nameof(rows));

        Rows = rows
            .Select(row => (IReadOnlyList<string>)row.ToList().AsReadOnly())
            .ToList()
            .AsReadOnly();

        if (Rows.Count == 0)
            throw new ArgumentException("Таблица не может быть пустой.", nameof(rows));
    }

    public void Accept(IDocumentVisitor visitor)
    {
        if (visitor is null)
            throw new ArgumentNullException(nameof(visitor));

        visitor.VisitTable(this);
    }
}

public sealed class Document
{
    private readonly List<IDocumentElement> _elements = new();

    public IReadOnlyList<IDocumentElement> Elements => _elements.AsReadOnly();

    public void AddElement(IDocumentElement element)
    {
        if (element is null)
            throw new ArgumentNullException(nameof(element));

        _elements.Add(element);
    }

    public string Export(IDocumentVisitor visitor)
    {
        if (visitor is null)
            throw new ArgumentNullException(nameof(visitor));

        foreach (var element in _elements)
        {
            element.Accept(visitor);
        }

        return visitor.GetResult();
    }
}
