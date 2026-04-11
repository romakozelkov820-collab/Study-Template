using Microsoft.VisualStudio.TestTools.UnitTesting;
using Study.LabWork1.Features.Task1;

using MsAssert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using MsCollectionAssert = Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert;

namespace Study.LabWork1.UnitTests.Features.Task1;

[TestClass]
public class MySetTests
{
    [TestMethod]
    public void Constructor_ShouldKeepOnlyUniqueValues()
    {
        var set = new MySet<int>(new[] { 1, 1, 2, 2, 3, 3 });

        MsAssert.AreEqual(3, set.Count);
        MsAssert.IsTrue(set.Contains(1));
        MsAssert.IsTrue(set.Contains(2));
        MsAssert.IsTrue(set.Contains(3));
    }

    [TestMethod]
    public void Union_ShouldReturnNewSet()
    {
        var left = new MySet<int>(new[] { 1, 2, 3 });
        var right = new MySet<int>(new[] { 3, 4, 5 });

        var result = left | right;

        MsCollectionAssert.AreEquivalent(
            new[] { 1, 2, 3, 4, 5 },
            result.ToArray());
    }

    [TestMethod]
    public void Difference_ShouldWorkCorrectly()
    {
        var left = new MySet<int>(new[] { 1, 2, 3, 4 });
        var right = new MySet<int>(new[] { 3, 4, 5 });

        var result = left - right;

        MsCollectionAssert.AreEquivalent(
            new[] { 1, 2 },
            result.ToArray());
    }

    [TestMethod]
    public void Intersection_ShouldWorkCorrectly()
    {
        var left = new MySet<int>(new[] { 1, 2, 3, 4 });
        var right = new MySet<int>(new[] { 3, 4, 5 });

        var result = left & right;

        MsCollectionAssert.AreEquivalent(
            new[] { 3, 4 },
            result.ToArray());
    }

    [TestMethod]
    public void SymmetricDifference_ShouldWorkCorrectly()
    {
        var left = new MySet<int>(new[] { 1, 2, 3, 4 });
        var right = new MySet<int>(new[] { 3, 4, 5, 6 });

        var result = left / right;

        MsCollectionAssert.AreEquivalent(
            new[] { 1, 2, 5, 6 },
            result.ToArray());
    }

    [TestMethod]
    public void Equality_ShouldCompareByValues()
    {
        var first = new MySet<int>(new[] { 1, 2, 3 });
        var second = new MySet<int>(new[] { 3, 2, 1 });

        MsAssert.IsTrue(first == second);
        MsAssert.IsFalse(first != second);
    }
}
