# MathForge.Mathematics

## Overview

Mathematical types and utilities for .NET.

## Features

- Vectors, matrices, geometric types, and numeric ranges.
- `Field<T>` for two-dimensional data; numeric comparisons and argument guards.

## Usage

```csharp
using MathForge.LinearAlgebra.Vectors;
using MathForge.Utilities.Comparers;

var vector = new Double2(3, 4);
var length = vector.Length;
var close = FloatingPointComparer.NearlyEquals(length, 5.0);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
