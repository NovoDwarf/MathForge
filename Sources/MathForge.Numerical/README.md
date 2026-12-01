# MathForge.Numerical

## Overview

Numerical functions and interpolation methods.

## Features

- Linear, bilinear, nearest-neighbor and polynomial interpolation.
- Gamma, beta, factorial, and error functions.
- Some algorithms and interpolation types remain incomplete. For example, the Numerical Recipes gamma implementation returns its input, and the zeta function does not implement analytic continuation.

## Usage

```csharp
using MathForge.Interpolations.Linear;

var midpoint = LinearInterpolation.Interpolate(0.0, 10.0, 0.5);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
