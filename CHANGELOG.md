# Changelog

## 1.1.0

This release expands the mathematical foundations and numerical and statistical capabilities of MathForge. Runtime targets are .NET 10 and .NET 11; the Roslyn tooling targets .NET Standard 2.0.

### Breaking changes and migration

- Distribution parameters are now supplied through typed constructors. `MathEntity.Set(params object[])`, `EntityParameterAttribute` and the associated source generator have been removed. Reconstruct the distribution to change its parameters; a parameterless constructor, where available, constructs a valid default distribution.
- Several distributions now use generic numeric types. Specify the appropriate floating-point type, and for discrete distributions also the integer outcome type (for example, `LaplaceDistribution<double>` and `BorelDistribution<int, double>`).
- Custom `IRandom` implementations must now implement `NextUInt16()`. The random base classes separate the native 16-, 32- and 64-bit output widths, and the Romu variants are exposed as individual generators. Review seeded sequence assumptions when upgrading.
- Review MathGuard usage: use the canonical `inputs..., paramName, message` argument order and the most specific guard for the precondition.

### Added and improved

- **Mathematics:** `UInt256` with generic integer arithmetic and conversions; generic Vector2/3/4 alongside named vectors; dense and fixed-size matrices, quaternion and transform operations; neighborhood enumeration and allocation-free span APIs; decimal decomposition and grid distance transforms; improved numeric comparisons and logarithmic arithmetic.
- **Random:** AES counter, ChaCha, BlaBla, Speck, PCG, Philox, ThreeFry, Squares, Tyche, Romu and extended Xoroshiro/Xoshiro families; explicit jump, long-jump, advancement and counter-based contracts.
- **Numerical:** improved LU, Cholesky and Householder QR decompositions, least-squares solving, stable interpolation and numerical edge-case handling.
- **Probability:** expanded univariate continuous and discrete laws, including Kumaraswamy, noncentral beta, PERT, reciprocal, Laplace, continuous Bernoulli, Borel, Delaporte and Conway–Maxwell–Poisson; new multivariate and directional laws, including Dirichlet, multinomial, multivariate normal and Student t, Kent and Bingham. Coverage includes density/mass, cumulative probabilities, moments, quantiles and sampling where supported by each law. Numerical limits and restricted distributions are documented in the package guide.
- **Statistics:** streaming statistics and covariance, weighted statistics, quantiles, rank correlations, regression, bootstrap, outlier detection, hypothesis tests, online regression, exponential smoothing and multinomial logit.
- **Optimization:** Brent and bounded integer search, Nelder–Mead, gradient and quasi-Newton methods, differential evolution, linear and nonlinear least squares, and two-phase simplex linear programming.
- **StochasticProcesses:** discrete and continuous Markov chains and analysis, diffusion and Ito steps, Poisson and renewal processes, birth–death and random walks, ARMA and Erlang C.
- **Graphs:** consistent directed/undirected adjacency, weighted graph representations, traversal, connected-component analysis, Dijkstra and A*.
- **Procedural:** terrain generation and hydrology, flow accumulation, river carving, lake filling, thermal, hydraulic and coastal erosion; deterministic and boundary-condition tests.
- **Compiler tooling:** canonical MathGuard validation, collection and shape guards, more specific analyzer/code-fix replacements, and generic vector generation.
- **Documentation and quality:** reorganized DocFX guides and package READMEs, executable examples, expanded AAA test coverage, release-scoped packages and stable-release-only GitHub Pages deployment.

### Release scope

13 runtime packages: MathForge.Core, MathForge.Hashing, MathForge.Mathematics, MathForge.Measurements, MathForge.Random, MathForge.Numerical, MathForge.Optimization, MathForge.Probability, MathForge.Statistics, MathForge.Graphs, MathForge.StochasticProcesses, MathForge.Procedural and MathForge.Nonsense.

Compiler tooling: MathForge.Analyzers.CSharp.

Deferred: MathForge.Algorithms, MathForge.Graphics, MathForge.Physics, MathForge.Cryptography, MathForge.MachineLearning and MathForge.SignalProcessing. Internal analyzer and source-generator projects are not published separately. The Windows MAUI example remains a source-only example.

For detailed API constraints and usage, see the [package guides](README.md) and [documentation](https://novodwarf.github.io/MathForge/).
