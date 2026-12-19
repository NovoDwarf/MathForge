# MathForge.Numerical

## Overview

MathForge.Numerical focuses on numerical analysis and scientific computing. Its domain is the translation of mathematical problems into computations that can be carried out with finite precision, especially when an exact solution is unavailable or impractical.

Accuracy, stability and convergence shape the choice of method. The right approach depends on how the problem is specified, what information is available about the input and how much approximation error the result can tolerate.

## API

- **Interpolation** — `LinearInterpolation`, `BilinearInterpolation`, `HermiteInterpolation`, `BarycentricInterpolation`, ...
- **Differentiation** — `SurfaceDerivatives`, `SurfaceSlope`, `SurfaceCurvature`, ...
- **Integration** — `SimpsonIntegrator`, `AdaptiveSimpsonIntegrator`, ...
- **Root finding** — `Bisection`, `ExponentialSearch`, ...
- **Polynomials and series** — `HornerPolynomial`, `PowerSeriesSummation<T>`, ...
- **Combinatorics** — `FactorialFunction`, `LogBinomialCoefficient`, ...
- **Special functions** — `GammaFunction`, `BetaFunction`, `ErrorFunction`, ...
- **Number theory** — `GreatestCommonDivisor`, `LeastCommonMultiple`, ...

## Interpolate between two samples

```csharp
using MathForge.Numerical.Interpolation.Linear;

var value = LinearInterpolation.Interpolate(10.0, 30.0, 0.25); // 15
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
