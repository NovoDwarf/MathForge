# MathForge.Optimization

## Overview

Numerical optimization for scalar functions.

## Features

- `GoldenSectionSearch` minimizes an objective over a bounded interval.
- `OptimizationResult` reports the point, value, iterations, and convergence.

## Usage

```csharp
using MathForge.LinearAlgebra.Vectors;
using MathForge.Optimization;

var bounds = new Range<double>(-5, 5);
var result = GoldenSectionSearch.Minimize(x => (x - 2) * (x - 2), bounds);
var minimum = result.Point;
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
