# MathForge.Probability

## Overview

MathForge.Probability focuses on the mathematical description of uncertainty. Events and random variables describe possible outcomes, while probability laws describe how likely those outcomes are and how they depend on one another.

The module connects analytical reasoning about a model with the generation of observations from it. These two perspectives support questions about likelihood, expected behavior, variability and the frequency of extreme outcomes.

## API

- **Continuous distributions** — `NormalDistribution<T>`, `ExponentialDistribution<T>`, `GammaDistribution<T>`, ...
- **Discrete distributions** — `BernoulliDistribution<TInteger, TReal>`, `BinomialDistribution<TInteger, TReal>`, `PoissonDistribution<TInteger, TReal>`, ...
- **Samplers** — `UniformSampler`, `GammaSampler<T>`, `CategoricalSampler<TReal>`, `GeometricSampler<TReal>`, ...
- **Distribution functions** — `BetaFunctions<T>`, `PoissonBinomialFunctions`, `NormalMomentFunctions`, ...
- **Characteristics** — `ICentralMoments<T>`, `ICumulants<T>`, `IDifferentialEntropy<T>`, ...
- **Weighted sampling** — `ProbabilityWeights`, `CategoricalTable<T>`, `AliasTable<T>`

## Evaluate and sample a standard normal distribution

```csharp
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Random.Generators.SplitMix;

var normal = new NormalDistribution<double>(0.0, 1.0);
var density = normal.ProbabilityDensity(0.0); // About 0.39894
var random = new SplitMix64(42);
var sample = normal.Sample(random);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
