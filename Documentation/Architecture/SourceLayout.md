# Source layout and naming

Choose the project that owns the mathematical operation. Within the project, group source files by domain and then by family. Create a folder when it has an implementation. Move files on disk and let SDK projects discover them. Existing namespace declarations remain stable across folder moves.

## Ownership

| Project under Sources | Where to put code |
| --- | --- |
| MathForge.Core | Shared metadata, attributes and base contracts |
| MathForge.Mathematics | Numerics, geometry, intervals, fields, topology and linear algebra |
| MathForge.Numerical | SpecialFunctions, Combinatorics, integration, interpolation, differentiation, series, stability and root finding |
| MathForge.Random | Generators by family, Seeding, Conversion and random primitives |
| MathForge.Probability | Probability laws, characteristics, distribution-specific sampling and shared probability arithmetic |
| MathForge.Statistics | Descriptive statistics of samples, summaries and correlations |
| MathForge.StochasticProcesses | Random processes and their state transitions |
| MathForge.Optimization | Objectives, solvers and optimization results |
| MathForge.MachineLearning | Models, training, prediction and metrics |
| MathForge.SignalProcessing | Signal transforms, filters and spectral analysis |
| MathForge.Measurements | Quantities, dimensions, units, conversions and schemas |
| MathForge.Physics | Physical quantities, models and mechanics |
| MathForge.Algorithms | Sorting and searching algorithms and their steps |
| MathForge.Graphs | Representations, edges, paths, traversal, pathfinding and results |
| MathForge.Graphics | Rasterization, filling, colors and imaging |
| MathForge.Procedural | Noise, fractals, sampling, oscillators and terrain generation |
| MathForge.Cryptography | Cryptographic transformations |
| MathForge.Hashing | Hash algorithms and their contracts |

Geometry owns clipping and intersections. Graphics consumes those operations. Compensated summation lives in Mathematics so geometry can use it without depending on Numerical. Its original namespace and a type forwarder in Numerical preserve existing references.

## Distribution families

Start in `MathForge.Probability/Distributions`. Choose the dimensionality and kind of law, then the family. For example, `Univariate/Discrete/Binomial` owns the Bernoulli and beta-binomial laws. Keep shared family code at the family root. A complex law can have a subfolder, as in `Univariate/Continuous/PhaseType/Hypoexponential`.

| Name | Responsibility |
| --- | --- |
| XDistribution | Public parameters, invariants and distribution contracts |
| XFunctions | Density or mass, cumulative probability, quantiles and mathematical evaluations |
| XSampler | Generation from an IRandom source |
| XConstants | Constants specific to the family |
| XMoments, XCumulants | Moment or cumulant calculations |
| XEvaluation | Several quantities calculated together |
| XTransitions | State transition calculations |
| XSupport, XParameters, XTable | A distinct support, parameter set or precomputed table when required |

Keep common distribution contracts in Abstractions and optional capabilities in Characteristics. A sampler used for one law belongs with that law. Reusable algorithms and tables belong in Sampling. Compute theoretical moments in Probability and observed sample statistics in Statistics.

## Names and compatibility

Use one primary type per file with matching PascalCase names. Omit generic arity from filenames. Use a descriptive suffix for partial files, for example `PerlinNoise.2D.cs`. Prefer the mathematical operation over broad names such as Utils or Helpers.

Use `T` for one numeric type, `TValue` for a sampled value, `TInteger` and `TReal` for discrete and real arithmetic, and `TSelf` for self-referencing generic math contracts. Use `TState`, `TResult`, `TVector` and `TMatrix` when these roles differ.

Use ProbabilityDensity for continuous laws and ProbabilityMass for discrete laws. Use CumulativeDistribution, SurvivalFunction, Quantile, QuantileFromSurvival, Sample and Contains consistently. Prefix logarithmic variants with Log. Keep existing interface spellings when implementing a contract.