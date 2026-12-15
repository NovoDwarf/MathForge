# MathForge.Probability

## Source layout

- [Distributions](Distributions) groups each distribution with its functions, sampler and family-specific numerical code.
- [Abstractions](Abstractions) defines the distribution contracts. [Characteristics](Characteristics) holds optional capabilities such as moments, entropy, quantiles and support.
- [Sampling](Sampling) contains shared sampling algorithms, transforms and tables.
- [Numerics](Numerics) contains shared probability arithmetic.

For example, the [binomial family](Distributions/Univariate/Discrete/Binomial) contains the Bernoulli distribution, functions, cumulants and sampler. Public namespaces remain independent of these folders.

## Usage

```csharp
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Random.Generators;

var distribution = new NormalDistribution<double>(0.0, 1.0);
var density = distribution.ProbabilityDensity(0.0);
var sample = distribution.Sample(new SplitMix64(42));
```

This module is experimental. Some distribution types are incomplete, including continuous Bernoulli, logit-normal and mixed Poisson.

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
