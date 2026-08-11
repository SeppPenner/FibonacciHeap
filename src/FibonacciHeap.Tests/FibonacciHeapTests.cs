// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FibonacciHeapTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="FibonacciHeap{TValue,TPriority}" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FibonacciHeap.Tests;

/// <summary>
/// A class to test the <see cref="FibonacciHeap{TValue,TPriority}"/> class.
/// </summary>
[TestClass]
public class FibonacciHeapTests
{
    /// <summary>
    /// Checks whether the push action returns the proper minimum value.
    /// </summary>
    [TestMethod]
    public void PushIntegersReturnsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>();

        heap.Push("a", 2);
        heap.Push("b", 1);

        Assert.AreEqual("b", heap.Pop().Value);
        Assert.AreEqual("a", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the decrease key action returns the proper minimum value.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyIntegersReturnsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>();

        var node = heap.Push("a", 20);
        heap.Push("b", 10);

        heap.DecreaseKey(node, 5);

        Assert.AreEqual("a", heap.Pop().Value);
        Assert.AreEqual("b", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the pop action returns the proper minimum value.
    /// </summary>
    [TestMethod]
    public void PopIntegersReturnsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>();

        heap.Push("a", 20);
        heap.Push("b", 10);

        heap.Pop();

        Assert.AreEqual("a", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the pop action returns the proper minimum value with a custom comparer.
    /// </summary>
    [TestMethod]
    public void PopOwnComparerReturnsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>(new ReversedIntComparer());

        heap.Push("a", 20);
        heap.Push("b", 10);

        Assert.AreEqual("a", heap.MinimumValue);
    }

    /// <summary>
    /// Checks whether the minimum value action throws an exception when the heap is empty.
    /// </summary>
    [TestMethod]
    public void WhenEmptyHeapThrowsException()
    {
        var heap = new FibonacciHeap<string, int>();
        Assert.ThrowsExactly<EmptyHeapException>(() => heap.MinimumValue);
    }

    /// <summary>
    /// Checks whether the pop action returns all values in ascending order, which covers the consolidation
    /// of the root list.
    /// </summary>
    [TestMethod]
    public void PopManyValuesReturnsThemInAscendingOrder()
    {
        var heap = new FibonacciHeap<int, int>();
        var priorities = new[] { 42, 7, 19, 3, 88, 15, 1, 63, 27, 5, 51, 34, 12, 76, 8 };

        foreach (var priority in priorities)
        {
            heap.Push(priority, priority);
        }

        var poppedValues = new List<int>();

        while (!heap.IsEmpty())
        {
            poppedValues.Add(heap.Pop().Value);
        }

        CollectionAssert.AreEqual(priorities.OrderBy(priority => priority).ToArray(), poppedValues.ToArray());
    }

    /// <summary>
    /// Checks whether the decrease key action moves a child node back to the front of the heap.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyOnChildNodeReturnsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>();
        var nodes = new List<HeapNode<string, int>>();

        for (var i = 0; i < 8; i++)
        {
            nodes.Add(heap.Push($"n{i}", 100 + i));
        }

        // The pop consolidates the root list, so that some of the nodes become children.
        heap.Pop();
        heap.DecreaseKey(nodes[7], 1);

        Assert.AreEqual("n7", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the decrease key action rejects a priority that is higher than the current one.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyWithHigherPriorityThrowsException()
    {
        var heap = new FibonacciHeap<string, int>();

        var node = heap.Push("a", 5);
        heap.Push("b", 10);

        Assert.ThrowsExactly<ArgumentException>(() => heap.DecreaseKey(node, 100));

        // The heap is untouched by the rejected call, so the smaller entry is still the minimum.
        Assert.AreEqual("a", heap.MinimumValue);
        Assert.AreEqual("a", heap.Pop().Value);
        Assert.AreEqual("b", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the decrease key action keeps an unchanged priority.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyWithSamePriorityKeepsProperMinimum()
    {
        var heap = new FibonacciHeap<string, int>();

        var node = heap.Push("a", 20);
        heap.Push("b", 10);

        heap.DecreaseKey(node, 20);

        Assert.AreEqual("b", heap.Pop().Value);
        Assert.AreEqual("a", heap.Pop().Value);
    }

    /// <summary>
    /// Checks whether the decrease key action judges the new priority by the comparer of the heap and not by the
    /// natural order of the priority type.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyWithOwnComparerUsesTheComparer()
    {
        var heap = new FibonacciHeap<string, int>(new ReversedIntComparer());

        heap.Push("a", 20);
        var node = heap.Push("b", 10);

        // The comparer reverses the order, so the larger number is the smaller priority. Lowering the number
        // therefore raises the priority and has to be rejected.
        Assert.ThrowsExactly<ArgumentException>(() => heap.DecreaseKey(node, 5));

        heap.DecreaseKey(node, 30);

        Assert.AreEqual("b", heap.MinimumValue);
    }

    /// <summary>
    /// Checks whether the decrease key action rejects a node of another heap.
    /// </summary>
    [TestMethod]
    public void DecreaseKeyWithForeignNodeThrowsException()
    {
        var heap = new FibonacciHeap<string, int>();
        var otherHeap = new FibonacciHeap<string, int>();

        heap.Push("a", 20);
        var foreignNode = otherHeap.Push("b", 10);

        Assert.ThrowsExactly<ArgumentException>(() => heap.DecreaseKey(foreignNode, 1));
    }

    /// <summary>
    /// Checks whether the null or empty check accepts a null enumerable.
    /// </summary>
    [TestMethod]
    public void IsNullOrEmptyReturnsTrueForNullEnumerable()
    {
        IEnumerable<string>? enumerable = null;

        Assert.IsTrue(enumerable.IsNullOrEmpty());
    }

    /// <summary>
    /// Checks whether the null or empty check distinguishes an empty from a filled enumerable.
    /// </summary>
    [TestMethod]
    public void IsNullOrEmptyReturnsProperResultForEnumerables()
    {
        Assert.IsTrue(Array.Empty<string>().IsNullOrEmpty());
        Assert.IsFalse(new[] { "a" }.IsNullOrEmpty());
    }
}
