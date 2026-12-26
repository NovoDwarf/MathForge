# MathForge.Algorithms

> **Release status:** Deferred from MathForge 1.1.0. This source project is not packaged in that release.

Generic sorting and searching algorithms, including execution traces for inspecting individual algorithm steps. Sorting operations act on caller-supplied data; binary search assumes the input is ordered according to its comparison. Select an algorithm based on its input assumptions rather than relying on a universal performance guarantee.

## Selected APIs

- **Sorting** — `BubbleSort<T>`, `InsertionSort<T>`, `HeapSort<T>`
- **Searching** — `BinarySearch<T>`
- **Execution tracing** — `SortingStep<T>`, `SearchStep<T>`

## Sort an array

```csharp
using MathForge.Algorithms.Sorting.Exchange;

int[] values = [3, 1, 2];
var sorter = new BubbleSort<int>();
sorter.Sort(values); // values now contains 1, 2, 3
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
