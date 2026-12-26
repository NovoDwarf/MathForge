# MathForge.Probability

Analytical probability laws and distribution-specific sampling. Continuous and discrete distributions expose the operations supported by each law, such as density or mass, cumulative probability, quantiles and moments. Sampling accepts a random source; theoretical moments are distinct from statistics calculated from observed samples.

## Construction and numerical types

Create distributions with their typed constructors. Parameters are validated at construction; changing a law means constructing another instance. Generic continuous laws use a floating-point scalar type `T`, while generic discrete laws use separate integer outcome and floating-point probability types, `TInteger` and `TReal`. The supported numeric constraints and available characteristic interfaces are documented on each distribution. A parameterless constructor, where available, creates a valid distribution with documented default parameters.

### Migration from earlier APIs

The new typed constructor API is a breaking change. Mutable parameter assignment and the generated parameter attribute infrastructure have been removed; there are no compatibility wrappers. Where a distribution became generic, supply the type arguments explicitly (for example, `LaplaceDistribution<double>` or `BorelDistribution<int, double>`). Reconstruct a distribution instead of modifying its parameters.

## Selected APIs

- **Continuous distributions** — `NormalDistribution<T>`, `ExponentialDistribution<T>`, `GammaDistribution<T>`
- **Discrete distributions** — `BernoulliDistribution<TInteger, TReal>`, `BinomialDistribution<TInteger, TReal>`, `PoissonDistribution<TInteger, TReal>`
- **Samplers** — `UniformSampler`, `GammaSampler<T>`, `CategoricalSampler<TReal>`, `GeometricSampler<TReal>`
- **Distribution functions** — `BetaFunctions<T>`, `PoissonBinomialFunctions`, `NormalMomentFunctions`
- **Characteristics** — `ICentralMoments<T>`, `ICumulants<T>`, `IDifferentialEntropy<T>`
- **Weighted sampling** — `ProbabilityWeights`, `CategoricalTable<T>`, `AliasTable<T>`

## Distribution coverage and numerical limits

- Multivariate normal, Student t, Dirichlet and generalized Dirichlet, multinomial and Ewens laws provide distribution-specific evaluation and sampling APIs.
- The multivariate Laplace and symmetric elliptical stable implementations provide sampling and characteristic functions; they do not supply a general normalized density. Bingham is restricted to diagonal concentration on the unit sphere and exposes an unnormalized log kernel and sampling. The Kent law provides normalized density and sampling.
- Mixed Poisson is a finite mixture of Poisson laws. The fractal parabolic distribution is a finite normalized rank model. Noncentral beta has noncentrality in its first shape.
- Numerical series and rejection samplers have finite work budgets. For extreme parameters, certain cumulative probabilities, quantiles, normalizers or samples can raise an arithmetic exception rather than return an unreliable approximation. The corresponding API documentation describes each limitation.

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
