# MathForge.Optimization

Bounded scalar optimization via golden-section search. It minimizes or maximizes a unimodal objective over a specified interval, with configurable convergence tolerance and iteration limits. The result reports the selected point and convergence state.

## Selected APIs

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
