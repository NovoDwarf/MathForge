# MathForge.Algorithms

## Overview

Array sorting and search utilities.

## Features

- Sorting algorithms include bubble sort and heap sort.
- `SortingAlgorithm<T>.OnStep` provides intermediate steps; `BinarySearch<T>` searches ordered data.
- Some declared algorithms are not implemented.

## Usage

```csharp
using MathForge.Processing.Sort.Exchange;

int[] values = [3, 1, 2];
var sorter = new BubbleSort<int>();
sorter.Sort(values);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
