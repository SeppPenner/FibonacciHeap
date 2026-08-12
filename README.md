FibonacciHeap
====================================

FibonacciHeap is an assembly/ library to build and use Fibonacci heaps in C#.

[![Build status](https://ci.appveyor.com/api/projects/status/4r73mgd973f5bek9?svg=true)](https://ci.appveyor.com/project/SeppPenner/fibonacciheap)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/FibonacciHeap.svg)](https://github.com/SeppPenner/FibonacciHeap/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/FibonacciHeap.svg)](https://github.com/SeppPenner/FibonacciHeap/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/FibonacciHeap.svg)](https://github.com/SeppPenner/FibonacciHeap/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/FibonacciHeap/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/FibonacciHeap/badge.svg)](https://snyk.io/test/github/SeppPenner/FibonacciHeap)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

## Basic usage
```csharp
public void Test()
{
    // The first type parameter is the value, the second one is the priority.
    var heap = new FibonacciHeap<string, int>();

    var nodeA = heap.Push("a", 20);
    heap.Push("b", 10);

    bool empty = heap.IsEmpty();
    var minimumValue = heap.MinimumValue;

    heap.DecreaseKey(nodeA, 5);

    var heapNode = heap.Pop();
    //...
}
```

A custom `IComparer<TPriority>` can be passed to the constructor to change the ordering:

```csharp
var heap = new FibonacciHeap<string, int>(new ReversedIntComparer());
```

## Available methods
```csharp
    public TValue? MinimumValue { get; }

    public HeapNode<TValue, TPriority> Push(TValue value, TPriority priority);

    public bool IsEmpty();

    public HeapNode<TValue, TPriority> Pop();

    public void DecreaseKey(HeapNode<TValue, TPriority> entry, TPriority newPriority);

    public IEnumerator<TValue?> GetEnumerator();
```

`MinimumValue` and `Pop` throw an `EmptyHeapException` if the heap is empty.

`DecreaseKey` throws an `ArgumentException` in two cases: if the node does not belong to the heap,
which includes a node that was already popped from it, and if the new priority is higher than the
current one, because a Fibonacci heap can only repair itself towards smaller priorities. The new
priority is judged by the comparer of the heap, so with a reversing comparer the numerically larger
value is the lower priority.

`GetEnumerator` returns the values in no particular order, not in heap order. Use `Pop` to get them
sorted.

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/FibonacciHeap/blob/master/Changelog.md).