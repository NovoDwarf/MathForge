# MathForge.Numerical

Numerical algorithms for finite-precision computation: interpolation, integration, differentiation, root finding, special functions and matrix decompositions. Individual methods have domain, precision and convergence requirements. The package uses MathForge.Mathematics for matrix and numeric representations.

## Selected APIs

- **Linear algebra** - `LuDecomposition<T>`, `CholeskyDecomposition<T>`, `QrDecomposition<T>`
- **Interpolation** — `LinearInterpolation`, `BilinearInterpolation`, `HermiteInterpolation`, `BarycentricInterpolation`
- **Differentiation** — `SurfaceDerivatives`, `SurfaceSlope`, `SurfaceCurvature`
- **Integration** — `SimpsonIntegrator`, `AdaptiveSimpsonIntegrator`
- **Root finding** — `Bisection`, `ExponentialSearch`
- **Polynomials and series** — `HornerPolynomial`, `PowerSeriesSummation<T>`
- **Combinatorics** — `FactorialFunction`, `LogBinomialCoefficient`
- **Special functions** — `GammaFunction`, `BetaFunction`, `ErrorFunction`
- **Number theory** — `GreatestCommonDivisor`, `LeastCommonMultiple`

## Interpolate between two samples

```csharp
using MathForge.Numerical.Interpolation.Linear;

var value = LinearInterpolation.Interpolate(10.0, 30.0, 0.25); // 15
```

## Solve a linear system

```csharp
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;

var matrix = new Matrix<double>(2, 2, [4, 1, 1, 3]);
var factors = CholeskyDecomposition<double>.Factor(matrix);
var solution = factors.Solve([6, 7]); // [1, 2]
```

| Decomposition | Input | Use |
| --- | --- | --- |
| `LuDecomposition<T>` | Square and nonsingular | Solve linear systems with partial pivoting |
| `CholeskyDecomposition<T>` | Square, exactly symmetric, positive definite | Solve symmetric positive definite systems |
| `QrDecomposition<T>` | Square or tall, full column rank | Solve least-squares problems via thin Householder QR |

Factorization does not modify the matrix. The same factors can solve multiple right-hand sides. Inputs must be finite. LU rejects zero pivots; Cholesky rejects non-positive pivots; QR rejects rank deficiency at the supplied relative tolerance (by default machine epsilon). Near-singular systems may be ill-conditioned; a successful factorization alone does not guarantee a small solution error.

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
