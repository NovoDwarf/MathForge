using System.Numerics;
using JetBrains.Annotations;
using MathForge.Intervals;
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
		ArgumentNullException.ThrowIfNull(objective);

		return Optimize((_, x) => objective(x), ReadOnlySpan<T>.Empty, bound, tolerance ?? Constants<T>.Tolerance, maxIterations, false);
	}

	/// <summary>
	/// Finds the minimum of a unimodal function
	/// with contiguous read-only state.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Minimize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T> 
		=> Optimize(objective, state, bound, tolerance ?? Constants<T>.Tolerance, maxIterations, false);

	#endregion

	#region Maximization

	/// <summary>
	/// Finds the maximum of a unimodal function.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Maximize<T>(Func<T, T> objective, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(objective);

		return Optimize((_, x) => objective(x), ReadOnlySpan<T>.Empty, bound, tolerance ?? Constants<T>.Tolerance, maxIterations, true);
	}

	/// <summary>
	/// Finds the maximum of a unimodal function
	/// with contiguous read-only state.
	/// </summary>
	[Pure]
	public static OptimizationResult<T> Maximize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T? tolerance = null, int maxIterations = DefaultMaxIterations) where T : struct, IFloatingPointIeee754<T>
		=> Optimize(objective, state, bound, tolerance ?? Constants<T>.Tolerance, maxIterations, true);

	#endregion

	#region Internals

	private static OptimizationResult<T> Optimize<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, Interval<T> bound, T tolerance, int maxIterations, bool maximize) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(objective);

		ValidateParameters(bound, tolerance, maxIterations);

		var a = bound.Start;
		var b = bound.End;

		if (a == b)
			return new OptimizationResult<T>(a, Evaluate(objective, state, a), 0, true);
		
		var ratio = Maths<T>.InverseGoldenRatio;
		var complement = T.One - ratio;

		var x1 = T.Lerp(a, b, complement);
		var x2 = T.Lerp(a, b, ratio);

		var f1 = Evaluate(objective, state, x1);
		var f2 = Evaluate(objective, state, x2);

		var iterations = 0;
		var converged = false;

		while (iterations < maxIterations)
		{
			if (b - a <= tolerance ||
			    T.BitIncrement(a) >= b)
			{
				converged = true;
				break;
			}

			if (x1 <= a || x2 >= b || x1 >= x2)
				break;

			var preferLeft = maximize
				? f1 >= f2
				: f1 <= f2;

			if (preferLeft)
			{
				b = x2;

				x2 = x1;
				f2 = f1;

				x1 = T.Lerp(a, b, complement);
				f1 = Evaluate(objective, state, x1);
			}
			else
			{
				a = x1;

				x1 = x2;
				f1 = f2;

				x2 = T.Lerp(a, b, ratio);
				f2 = Evaluate(objective, state, x2);
			}

			iterations++;
		}

		converged |= b - a <= tolerance || T.BitIncrement(a) >= b;

		var point = T.Lerp(a, b, Fractions<T>.Half);
		var value = Evaluate(objective, state, point);
		
		SelectBetter(x1, f1, maximize, ref point, ref value);
		SelectBetter(x2, f2, maximize, ref point, ref value);
		SelectBetter(a, Evaluate(objective, state, a), maximize, ref point, ref value);
		SelectBetter(b, Evaluate(objective, state, b), maximize, ref point, ref value);

		return new OptimizationResult<T>(point, value, iterations, converged);
	}

	private static T Evaluate<T>(SpanObjective<T> objective, ReadOnlySpan<T> state, T point) where T : IFloatingPointIeee754<T>
	{
		var value = objective(state, point);

		if (T.IsNaN(value)) 
			throw new ArithmeticException("The objective function returned NaN.");
		

		return value;
	}

	private static void SelectBetter<T>(T candidate, T candidateValue, bool maximize, ref T point, ref T value) where T : IFloatingPointIeee754<T>
	{
		var better = maximize
			? candidateValue > value 
			: candidateValue < value;

		if (!better)
			return;

		point = candidate;
		value = candidateValue;
	}

	private static void ValidateParameters<T>(Interval<T> bound, T tolerance, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(bound.Start);
		MathArgumentException.ThrowIfNotFinite(bound.End);

		if (bound.Start > bound.End)
			throw new ArgumentOutOfRangeException(nameof(bound));

		MathArgumentException.ThrowIfNotFinite(tolerance);
		MathArgumentException.ThrowIfNegative(tolerance);
		MathArgumentException.ThrowIfNegativeOrZero(maxIterations);
	}

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The default absolute optimization tolerance.</summary>
		public static readonly T Tolerance = T.Sqrt(Floats<T>.MachineEpsilon);
	}

	#endregion
}