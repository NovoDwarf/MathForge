# MathForge.Statistics

Descriptive statistics and paired-sample calculation, including five-number summaries, covariance and Pearson correlation. For the five-number summary use two or more finite observations; quartiles are the medians of the two halves, excluding the central observation from both halves when the count is odd. The package does not implement a general statistical-inference framework.

## Selected APIs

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
