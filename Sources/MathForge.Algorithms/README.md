# MathForge.Algorithms

## Overview

MathForge.Algorithms focuses on general-purpose methods for organizing, searching and transforming data. It brings together techniques that apply across problem domains, from operations on individual sequences to strategies for breaking a computation into smaller problems.

Different algorithms can produce the same result while making very different demands on time, memory and the arrangement of the input. Understanding those trade-offs is part of the module’s purpose.

## API

- **Sorting** — `BubbleSort<T>`, `InsertionSort<T>`, `HeapSort<T>`, ...
- **Searching** — `BinarySearch<T>`, ...
- **Execution tracing** — `SortingStep<T>`, `SearchStep<T>`

## Sort an array

```csharp
using MathForge.Algorithms.Sorting.Exchange;

int[] values = [3, 1, 2];
var sorter = new BubbleSort<int>();
sorter.Sort(values); // values now contains 1, 2, 3
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
