using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.Series.Summation;

/// <summary>
/// Provides centered summation algorithms for non-negative series.
/// </summary>
/// <remarks>
/// Tail convergence estimates require non-increasing adjacent
/// term ratios when moving away from the maximum summand.
/// </remarks>
public static class CenteredSeriesSummation
{
	#region Ratio-Based Summation

	/// <summary>
	/// Calculates a normalized series sum using adjacent term ratios.
	/// </summary>
	/// <remarks>
	/// The center term is assumed to have a normalized value of one.
	/// </remarks>
	[Pure]
	public static T Sum<T>(T center, T minimum, Func<T, T> rightRatio, Func<T, T> leftRatio, T tolerance, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(rightRatio);
		MathGuard.ThrowIfNull(leftRatio);

		ValidateParameters(center, minimum, tolerance, maxIterations);

		var sum = new CompensatedSum<T>();

		sum.Add(T.One);

		SumRight(center, rightRatio, tolerance, maxIterations, ref sum);
		SumLeft(center, minimum, leftRatio, tolerance, maxIterations, ref sum);

		return sum.Value;
	}

	private static void SumRight<T>(T center, Func<T, T> ratioFunction, T tolerance, int maxIterations, ref CompensatedSum<T> sum) where T : IFloatingPointIeee754<T>
	{
		var index = center;
		var term = T.One;

		for (var i = 0; i < maxIterations; i++)
		{
			index = Increment(index);

			var ratio = ratioFunction(index);

			ValidateRatio(ratio);

			term *= ratio;

			sum.Add(term);

			if (HasConverged(term, ratio, sum.Value, tolerance))
				return;
		}

		throw new ArithmeticException("Right series summation did not converge.");
	}

	private static void SumLeft<T>(T center, T minimum, Func<T, T> ratioFunction, T tolerance, int maxIterations, ref CompensatedSum<T> sum) where T : IFloatingPointIeee754<T>
	{
		var index = center;
		var term = T.One;

		for (var i = 0; i < maxIterations; i++)
		{
			if (NumericUtils.LessThanOrEqual(index, minimum, T.Zero))
				return;

			var ratio = ratioFunction(index);

			ValidateRatio(ratio);

			term *= ratio;
			index = Decrement(index);

			sum.Add(term);

			if (NumericUtils.Approximately(index, minimum, T.Zero) || HasConverged(term, ratio, sum.Value, tolerance))
				return;
		}

		throw new ArithmeticException(
			"Left series summation did not converge.");
	}

	#endregion

	#region Logarithmic Summation

	/// <summary>
	/// Calculates the logarithm of a non-negative series sum.
	/// </summary>
	/// <remarks>
	/// The initial index must not be to the right of the maximum
	/// summand. The series must be unimodal and log-concave.
	/// </remarks>
	[Pure]
	public static T LogSum<T>(Func<T, T> logTerm, T initial, T minimum, T tolerance, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(logTerm);

		ValidateParameters(initial, minimum, tolerance, maxIterations);

		var (center, logCenter) = FindMaximum(logTerm, initial, maxIterations);
		var sum = new CompensatedSum<T>();

		sum.Add(T.One);

		SumLogDirection(logTerm, center, logCenter, minimum, true, tolerance, maxIterations, ref sum);
		SumLogDirection(logTerm, center, logCenter, minimum, false, tolerance, maxIterations, ref sum);

		return logCenter + T.Log(sum.Value);
	}

	private static void SumLogDirection<T>(Func<T, T> logTerm, T center, T logCenter, T minimum, bool right, T tolerance, int maxIterations, ref CompensatedSum<T> sum) where T : IFloatingPointIeee754<T>
	{
		var index = center;
		var previous = logCenter;

		for (var i = 0; i < maxIterations; i++)
		{
			if (!right && NumericUtils.LessThanOrEqual(index, minimum, T.Zero))
				return;

			index = right
				? Increment(index)
				: Decrement(index);

			var logarithm = logTerm(index);

			MathGuard.ThrowIfIsNaN(logarithm, MathGuardExceptionKind.Arithmetic, null, "Invalid logarithmic series term.");
			MathGuard.ThrowIfEquals(logarithm, T.PositiveInfinity, MathGuardExceptionKind.Arithmetic, null, "Invalid logarithmic series term.");

			var term = T.Exp(logarithm - logCenter);

			sum.Add(term);

			var ratio = T.Exp(logarithm - previous);

			if ((!right && NumericUtils.Approximately(index, minimum, T.Zero)) || HasConverged(term, ratio, sum.Value, tolerance))
				return;
			
			previous = logarithm;
		}

		throw new ArithmeticException("Logarithmic series summation did not converge.");
	}

	private static (T Index, T LogValue) FindMaximum<T>(Func<T, T> logTerm, T initial, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		var index = initial;
		var current = logTerm(index);

		for (var i = 0; i < maxIterations; i++)
		{
			var nextIndex = Increment(index);
			var next = logTerm(nextIndex);

			MathGuard.ThrowIfIsNaN(next, MathGuardExceptionKind.Arithmetic, null, "Invalid logarithmic series term.");
			MathGuard.ThrowIfEquals(next, T.PositiveInfinity, MathGuardExceptionKind.Arithmetic, null, "Invalid logarithmic series term.");

			if (NumericUtils.LessThanOrEqual(next, current, T.Zero) && T.IsFinite(current))
				return (index, current);

			index = nextIndex;
			current = next;
		}

		throw new ArithmeticException("Unable to locate the maximum series term.");
	}

	#endregion

	#region Internals

	private static bool HasConverged<T>(T term, T ratio, T sum, T tolerance) where T : IFloatingPointIeee754<T>
	{
		if (T.IsZero(term))
			return true;

		if (!(NumericUtils.GreaterThanOrEqual(ratio, T.Zero, T.Zero) && NumericUtils.LessThan(ratio, T.One, T.Zero)))
			return false;

		return NumericUtils.LessThanOrEqual((term / sum) * ratio, tolerance * (T.One - ratio), T.Zero);
	}

	private static T Increment<T>(T value) where T : IFloatingPointIeee754<T>
	{
		var result = value + T.One;

		MathGuard.ThrowIfNotFinite(result, MathGuardExceptionKind.Arithmetic, null, "Series index exceeds the numerical range.");
		MathGuard.ThrowIfNotEquals(result - value, T.One, MathGuardExceptionKind.Arithmetic, null, "Series index exceeds the numerical range.");

		return result;
	}

	private static T Decrement<T>(T value) where T : IFloatingPointIeee754<T>
	{
		var result = value - T.One;

		MathGuard.ThrowIfNotFinite(result, MathGuardExceptionKind.Arithmetic, null, "Series index exceeds the numerical range.");
		MathGuard.ThrowIfNotEquals(value - result, T.One, MathGuardExceptionKind.Arithmetic, null, "Series index exceeds the numerical range.");

		return result;
	}

	private static void ValidateRatio<T>(T ratio) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotNonNegativeFinite(ratio, MathGuardExceptionKind.Arithmetic, null, "Invalid series term ratio.");
	}

	private static void ValidateParameters<T>(T center, T minimum, T tolerance, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(center);
		MathGuard.ThrowIfNotFinite(minimum);

		MathGuard.ThrowIfLessThan(center, minimum, MathGuardExceptionKind.OutOfRangeDefault, nameof(center), null);
		MathGuard.ThrowIfNotInteger(center, MathGuardExceptionKind.OutOfRangeDefault, nameof(center), null);
		MathGuard.ThrowIfNotInteger(minimum, MathGuardExceptionKind.OutOfRangeDefault, nameof(center), null);

		MathGuard.ThrowIfNotOpenProbability(tolerance, MathGuardExceptionKind.OutOfRangeDefault, nameof(tolerance), null);

		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxIterations);
	}

	#endregion
}