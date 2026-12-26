# MathForge.Statistics

Descriptive and streaming statistics, regression, hypothesis tests and resampling. For the five-number summary use two or more finite observations; quartiles are the medians of the two halves, excluding the central observation from both halves when the count is odd. The package does not implement a general statistical-inference framework.

## Selected APIs

- **Online regression** - `OnlineRegression.Add` returns an immutable accumulator for paired observations. Persist its six centered moments to resume accumulation.
- **Exponential smoothing** - `ExponentialSmoothing.Weight` derives an observation weight from elapsed time and half-life; `Update` maintains the weighted mean and central population variance.
- **Discrete choice** - `MultinomialLogit.Probabilities` and `Sample` compute softmax probabilities and sample alternatives at a positive temperature.

- **Group comparisons** — `OneWayAnova.Test` assumes independent groups with equal variances. `RankTests.MannWhitney` and `RankTests.Wilcoxon` use two-sided normal approximations with tie and continuity corrections. Wilcoxon discards zero differences. Use caution with small samples.
- **Distribution comparison** — `KolmogorovSmirnov.TwoSample` computes an exact two-sided probability for independent samples from a continuous null distribution. It rejects ties and takes O(nm) time.
- **Outliers** — `TukeyFences.Detect` returns original observation indices outside the type-7 quartile fences.

- **Inference** — `TTest.OneSample`, `Paired` and `Welch` report two-sided p-values and central confidence intervals using Student t functions from MathForge.Probability. Each sample needs at least two observations. Zero standard error makes the test undefined.
- **Resampling** — `Bootstrap.PercentileInterval` resamples observations with replacement using the supplied random stream and a statistic over a read-only span.
- **Regression** — `LinearRegression.Fit` reports the fitted line, R², residual standard error and coefficient standard errors assuming independent errors of equal variance. R² is undefined for constant responses.

- **Paired observations** — `RunningCovariance<T>` tracks population and sample covariance, Pearson correlation and the slope and intercept of a simple linear regression with an intercept. Constant predictors yield undefined coefficients.
- **Rank correlation** — `RankCorrelation.Spearman` assigns average ranks to ties. `KendallTauB` corrects for ties in either sample and compares all pairs in quadratic time.
- **Weighted observations** — `WeightedStatistics` accumulates the population mean and variance with nonnegative weights.

- **Streaming** — `RunningStatistics<T>.Add` and `Merge` accumulate the mean and both sample and population variance. Undefined estimates return NaN.
- **Quantiles** — `Quantile.Calculate` interpolates at index (n − 1)p in a sorted copy. Its quartiles can differ from the median-of-halves convention below.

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
