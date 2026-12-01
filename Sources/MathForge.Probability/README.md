# MathForge.Probability

## Overview

Probability distributions and sampling.

## Features

- `Distribution` exposes density, cumulative distribution, quantile, and sampling APIs.
- Includes normal, binomial, gamma, and other distributions.
- The module is experimental. `UniformDistribution.Quantile`, `BetaDistribution.Quantile`, and `TriangularDistribution.Quantile` are placeholders and currently return the input probability.

## Usage

```csharp
using MathForge.Distributions.Univariate.Continuous.Unbounded;
using MathForge.Random.Generators;

var distribution = new NormalDistribution();
distribution.Set(0.0, 1.0);
var density = distribution.ProbabilityDensity(0.0);
var sample = distribution.Sample(new SplitMix64(42));
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
