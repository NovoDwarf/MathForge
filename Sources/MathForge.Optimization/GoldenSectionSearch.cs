using System.Numerics;
using JetBrains.Annotations;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Optimization.Results;

namespace MathForge.Optimization;

/// <summary>
/// Provides bounded scalar optimization using the golden-section method.
/// </summary>
/// <remarks>
/// The objective function is expected to be unimodal
/// within the specified interval.
/// </remarks>
public static class GoldenSectionSearch
{
	private const int DefaultMaxIterations = 1000;

	#region Minimization

	/// <summary>
	/// Finds the minimum of a unimodal function.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Minimize<T>(Func<T, T> objective, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(objective);

		return Optimize((_, x) => objective(x), ReadOnlySpan<T>.Empty, bound, tolerance ?? Floats<T>.SqrtMachineEpsilon, maxIterations, false);
	}

	/// <summary>
	/// Finds the minimum of a unimodal function
	/// with contiguous read-only state.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Minimize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
		=> Optimize(objective, state, bound, tolerance ?? Floats<T>.SqrtMachineEpsilon, maxIterations, false);

	#endregion

	#region Maximization

	/// <summary>
	/// Finds the maximum of a unimodal function.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Maximize<T>(Func<T, T> objective, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(objective);

		return Optimize((_, x) => objective(x), ReadOnlySpan<T>.Empty, bound, tolerance ?? Floats<T>.SqrtMachineEpsilon, maxIterations, true);
	}

	/// <summary>
	/// Finds the maximum of a unimodal function
	/// with contiguous read-only state.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Maximize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
		=> Optimize(objective, state, bound, tolerance ?? Floats<T>.SqrtMachineEpsilon, maxIterations, true);

	#endregion

	#region Internals

	private static OptimizationResult<T> Optimize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T tolerance, int maxIterations, bool maximize) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(objective);

		ValidateParameters(bound, tolerance, maxIterations);

		var a = bound.Start;
		var b = bound.End;

		if (NumericUtils.Approximately(a, b, T.Zero))
			return new OptimizationResult<T>(a, Evaluate(objective, state, a), 0, true);

		var ratio = Maths<T>.InverseGoldenRatio;
		var complement = T.One - ratio;

		var x1 = T.Lerp(a, b, complement);
		var x2 = T.Lerp(a, b, ratio);

		var f1 = Evaluate(objective, state, x1);
		var f2 = Evaluate(objective, state, x2);

		// Each step reuses one sample and evaluates only the new interior point.
		var iterations = 0;
		while (iterations < maxIterations && !HasConverged(a, b, tolerance))
		{
			if (NumericUtils.LessThanOrEqual(x1, a, T.Zero) || NumericUtils.GreaterThanOrEqual(x2, b, T.Zero) ||
			    NumericUtils.GreaterThanOrEqual(x1, x2, T.Zero))
				break;

			var preferLeft = maximize
				? NumericUtils.GreaterThanOrEqual(f1, f2, T.Zero)
				: NumericUtils.LessThanOrEqual(f1, f2, T.Zero);

			if (preferLeft)
			{
				(b, x2, f2) = (x2, x1, f1);

				x1 = T.Lerp(a, b, complement);
				f1 = Evaluate(objective, state, x1);
			}
			else
			{
				(a, x1, f1) = (x1, x2, f2);

				x2 = T.Lerp(a, b, ratio);
				f2 = Evaluate(objective, state, x2);
			}

			iterations++;
		}

		var point = T.Lerp(a, b, Fractions<T>.Half);
		var value = Evaluate(objective, state, point);

		SelectBetter(x1, f1, maximize, ref point, ref value);
		SelectBetter(x2, f2, maximize, ref point, ref value);
		SelectBetter(a, Evaluate(objective, state, a), maximize, ref point, ref value);
		SelectBetter(b, Evaluate(objective, state, b), maximize, ref point, ref value);

		return new OptimizationResult<T>(point, value, iterations, HasConverged(a, b, tolerance));
	}

	private static bool HasConverged<T>(T a, T b, T tolerance) where T : IFloatingPointIeee754<T>
		=> NumericUtils.Approximately(a, b, tolerance) || NumericUtils.GreaterThanOrEqual(T.BitIncrement(a), b, T.Zero);

	private static T Evaluate<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, T point) where T : IFloatingPointIeee754<T>
	{
		var value = objective(state, point);

		MathGuard.ThrowIfIsNaN(value);

		return value;
	}

	private static void SelectBetter<T>(T candidate, T candidateValue, bool maximize, ref T point, ref T value) where T : IFloatingPointIeee754<T>
	{
		var better = maximize
			? NumericUtils.GreaterThan(candidateValue, value, T.Zero)
			: NumericUtils.LessThan(candidateValue, value, T.Zero);

		if (!better)
			return;

		point = candidate;
		value = candidateValue;
	}

	private static void ValidateParameters<T>(Interval<T> bound, T tolerance, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(bound.Start);
		MathGuard.ThrowIfNotFinite(bound.End);

		MathGuard.ThrowIfGreaterThan(bound.Start, bound.End, MathGuardExceptionKind.OutOfRangeDefault, nameof(bound), null);

		MathGuard.ThrowIfNotNonNegativeFinite(tolerance);
		MathGuard.ThrowIfNegativeOrZero(maxIterations);
	}

	#endregion
}
