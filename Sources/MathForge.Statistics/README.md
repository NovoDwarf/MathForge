# MathForge.Statistics

## Overview

MathForge.Statistics focuses on drawing conclusions from observed data. Descriptive statistics summarize patterns and variability within a dataset. Statistical inference asks what those observations suggest about a wider population and how uncertain those conclusions are.

The field covers individual variables, relationships among variables and comparisons between groups. The meaning of a result depends on how observations were collected and which assumptions the analysis makes.

## API

- **Descriptive statistics** — `FiveNumberSummary`, `ListExtensions`
- **Correlation and covariance** — `PearsonCorrelation`, `Covariance`

Import `MathForge.Statistics.Descriptive` for the `IList<double>` extension methods and `MathForge.Statistics.Correlation` for paired samples.

## Inspect the middle half of a sample

```csharp
using MathForge.Statistics.Descriptive;

double[] samples = [8, 2, 6, 4, 10];
var summary = FiveNumberSummary.Calculate(samples);
var spread = summary.q3 - summary.q1; // 9 - 3 = 6
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
