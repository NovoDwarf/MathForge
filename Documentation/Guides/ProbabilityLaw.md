# Evaluate a probability law

For a standard normal random variable, calculate a threshold with cumulative probability 0.95 and evaluate the corresponding upper tail. Then generate a sample using an explicit random source.

**Package:** MathForge.Probability

## Specify the distribution

```csharp
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Random.Generators.Philox;
```

[NormalDistribution&lt;T&gt;](xref:MathForge.Distributions.Univariate.Continuous.Normal.NormalDistribution%601) takes the mean and standard deviation. Set them to zero and one for the standard normal law.

[!code-csharp[](../examples/Program.cs#Normal)]

The threshold is approximately 1.64485, and the survival probability at that threshold is approximately 0.05. The generated sample is a finite pseudo-random observation of the specified law.

## Interpret the result

A density at a continuous outcome is not the probability of observing that exact outcome. A cumulative probability or interval integral answers a probability question. For the upper tail, prefer `SurvivalFunction` to computing one minus a CDF that may have rounded to one.

The sample is reproducible with the same generator, seed, configuration and implementation. It is not expected to equal the analytical mean.

See [probability-distribution concepts](../concepts/ProbabilityDistributions.md) for the distinction between densities, mass functions and quantiles.
