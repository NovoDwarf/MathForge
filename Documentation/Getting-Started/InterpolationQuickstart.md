# Quickstart: linear interpolation

Create a console application and calculate the value one quarter of the distance from 10 to 30. This example uses `MathForge.Numerical`.

## 1. Create a project

```sh
dotnet new console -n MathForgeExample -f net10.0
cd MathForgeExample
dotnet add package MathForge.Numerical
```

Use `--prerelease` only if you need functionality available exclusively in a release candidate.

## 2. Calculate the interpolated value

Replace the contents of `Program.cs` with:

[!code-csharp[](../examples/Quickstart/Program.cs)]

## 3. Run the application

```sh
dotnet run
```

Expected output:

```text
15
```

## Interpretation

[LinearInterpolation](xref:MathForge.Numerical.Interpolation.Linear.LinearInterpolation) evaluates

`a + (b - a) * t`

where `a` and `b` are the endpoints and `t` is the interpolation parameter. Here, `t = 0.25`, so the result is 15. A parameter in the interval [0, 1] interpolates between the endpoints; a parameter outside this interval extrapolates. The operation does not clamp its argument.

See [MathForge.Numerical](../modules/MathForge.Numerical/README.md) for other interpolation and approximation methods.
