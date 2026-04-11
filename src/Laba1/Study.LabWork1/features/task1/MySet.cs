using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Study.LabWork1.Features.Task1;

public sealed class MySet<T> : IEnumerable<T>, IEquatable<MySet<T>>
{
    private readonly HashSet<T> _items;

    public IReadOnlyCollection<T> Items => _items.ToList().AsReadOnly();
    public int Count => _items.Count;

    public MySet(IEnumerable<T> items)
    {
        if (items is null)
            throw new ArgumentNullException(nameof(items));

        _items = new HashSet<T>(items);
    }

    public bool Contains(T item) => _items.Contains(item);

    public override string ToString()
    {
        return "{" + string.Join(", ", _items) + "}";
    }

    public bool Equals(MySet<T>? other)
    {
        if (ReferenceEquals(null, other))
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return _items.SetEquals(other._items);
    }

    public override bool Equals(object? obj)
    {
        return obj is MySet<T> other && Equals(other);
    }

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (var item in _items.OrderBy(x => x?.GetHashCode() ?? 0))
        {
            hash = hash * 31 + (item?.GetHashCode() ?? 0);
        }

        return hash;
    }

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static MySet<T> operator |(MySet<T> left, MySet<T> right)
    {
        ValidateOperands(left, right);
        return new MySet<T>(left._items.Union(right._items));
    }

    public static MySet<T> operator -(MySet<T> left, MySet<T> right)
    {
        ValidateOperands(left, right);
        return new MySet<T>(left._items.Except(right._items));
    }

    public static MySet<T> operator &(MySet<T> left, MySet<T> right)
    {
        ValidateOperands(left, right);
        return new MySet<T>(left._items.Intersect(right._items));
    }

    public static MySet<T> operator /(MySet<T> left, MySet<T> right)
    {
        ValidateOperands(left, right);

        var result = new HashSet<T>(left._items);
        result.SymmetricExceptWith(right._items);
        return new MySet<T>(result);
    }

    public static bool operator ==(MySet<T>? left, MySet<T>? right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(MySet<T>? left, MySet<T>? right) => !(left == right);

    private static void ValidateOperands(MySet<T>? left, MySet<T>? right)
    {
        if (left is null)
            throw new ArgumentNullException(nameof(left));

        if (right is null)
            throw new ArgumentNullException(nameof(right));
    }
}
