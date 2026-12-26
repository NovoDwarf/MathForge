# MathForge.Optimization

Linear programming, least squares, bounded global search and local optimization. Golden-section search minimizes or maximizes a unimodal objective over a specified interval, with configurable convergence tolerance and iteration limits. The result reports the selected point and convergence state.

## Selected APIs

- **Integer optimization** - `BoundedIntegerSearch.Maximize` searches bounded nonnegative integer variables with exact `BigInteger` objective coefficients and a downward-closed feasibility predicate. Check `IntegerSolution.IsOptimal` before treating the returned value as a proven optimum.

- **Linear programming** — `Simplex.Maximize` solves dense problems with nonnegative variables and constraints Ax ≤ b. Negate a row and its bound for a lower bound. Check the returned status before accessing the solution. Pivot and reduced-cost tolerances are absolute after row scaling.
- **Global search** — `DifferentialEvolution.Minimize` uses a supplied random stream and finite coordinate bounds. Equal bounds fix a coordinate. Convergence measures the population objective spread and does not certify global optimality.

- **Nonlinear least squares** — `NonlinearLeastSquares.GaussNewton` and `LevenbergMarquardt` minimize half the sum of squared residuals. Write every residual and every row-major Jacobian entry into the supplied buffers. The latter method augments the QR system with damping rows and can fit underdetermined models.
- **Gradient methods** — `GradientSearch.Lbfgs` keeps a bounded history of correction pairs. `ConjugateGradient` implements nonlinear Polak–Ribière+ with descent restarts. Both accept analytic gradients and use Armijo backtracking.

- **Bounded search** — `BrentSearch.Minimize` combines parabolic interpolation with golden-section steps and checks both endpoints.
- **Multivariate search** — `NelderMead.Minimize` requires only objective values. `GradientSearch.GradientDescent` and `GradientSearch.Bfgs` take a callback writing the analytic gradient into a supplied span. Both use Armijo backtracking and stop on the gradient infinity norm. BFGS uses quadratic storage.
- **Multivariate results** — `MultivariateResult` reports the final point, objective value, iterations and convergence. Check `Converged` before using the result. A failed line search or exhausted iteration budget returns false.

- **Linear least squares** — `LinearLeastSquares.Solve` and `SolveWeighted` use Householder QR. Supply a full-column-rank design matrix with one row per observation. Add a column of ones for an intercept. Weights multiply squared residuals and must be finite and nonnegative. The weighted design must retain full rank.

- **Scalar optimization** — `GoldenSectionSearch`
- **Objective functions** — `SpanObjective<T>`
- **Results** — `OptimizationResult<T>`

## Find the minimum of a quadratic

```csharp
using MathForge.Intervals;
using MathForge.Optimization;

var bounds = new Interval<double>(-5, 5);
var result = GoldenSectionSearch.Minimize(x => (x - 2) * (x - 2), bounds);

if (result.Converged)
    System.Console.WriteLine(result.Point); // Approximately 2
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
