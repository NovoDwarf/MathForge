# MathForge.Probability

Analytical probability laws and distribution-specific sampling. Continuous and discrete distributions expose the operations supported by each law, such as density or mass, cumulative probability, quantiles and moments. Sampling accepts a random source; theoretical moments are distinct from statistics calculated from observed samples.

## Selected APIs

- **Continuous distributions** — `NormalDistribution<T>`, `ExponentialDistribution<T>`, `GammaDistribution<T>`
- **Discrete distributions** — `BernoulliDistribution<TInteger, TReal>`, `BinomialDistribution<TInteger, TReal>`, `PoissonDistribution<TInteger, TReal>`
- **Samplers** — `UniformSampler`, `GammaSampler<T>`, `CategoricalSampler<TReal>`, `GeometricSampler<TReal>`
- **Distribution functions** — `BetaFunctions<T>`, `PoissonBinomialFunctions`, `NormalMomentFunctions`
- **Characteristics** — `ICentralMoments<T>`, `ICumulants<T>`, `IDifferentialEntropy<T>`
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
