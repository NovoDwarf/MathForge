using System.Numerics;

namespace MathForge.Optimization.Results;

/// <summary>
/// Represents the result of a numerical optimization.
/// </summary>
/// <typeparam name="T">The numeric type.</typeparam>
public readonly record struct OptimizationResult<T>(
	T Point,
	T Value,
	int Iterations,
	bool Converged)
	where T : IFloatingPointIeee754<T>;
