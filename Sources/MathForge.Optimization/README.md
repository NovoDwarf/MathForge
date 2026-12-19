# MathForge.Optimization

## Overview

MathForge.Optimization focuses on finding the best solution among a set of possible choices. An objective describes what to minimize or maximize, decision variables describe what can change, and constraints determine which solutions are feasible.

The field spans continuous and discrete decisions, local and global optima, and problems with one or several competing objectives. The structure of a problem determines which search strategies make sense.

## API

- **Scalar optimization** — `GoldenSectionSearch`
- **Objective functions** — `SpanObjective<T>`
- **Results** — `OptimizationResult<T>`

## Find the minimum of a quadratic

```csharp
using MathForge.Intervals;
using MathForge.Optimization;

var bounds = new Interval<double>(-5, 5);
var result = GoldenSectionSearch.Minimize(x => (x - 2) * (x - 2), bounds);

if (result.Converged)
    System.Console.WriteLine(result.Point); // Approximately 2
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
