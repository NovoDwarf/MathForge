using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.RootFinding;

/// <summary>
/// Provides numerical root-finding methods based on interval bisection.
/// </summary>
public static class Bisection
{
	/// <summary>
	/// Finds a root of a monotonic function within the specified interval.
	/// </summary>
	public static T Solve<T>(Func<T, T> function, T lower, T upper, bool increasing, int maxIterations) where T : IFloatingPointIeee754<T>
		=> Solve(function, T.Zero, lower, upper, increasing, maxIterations);

	/// <summary>
	/// Finds an argument at which a monotonic function reaches
	/// the specified target value.
	/// </summary>
	/// <typeparam name="T">The floating-point numeric type.</typeparam>
	/// <param name="function">The monotonic function to evaluate.</param>
	/// <param name="target">The target function value.</param>
	/// <param name="lower">The lower search boundary.</param>
	/// <param name="upper">The upper search boundary.</param>
	/// <param name="increasing">
	/// Whether the function is monotonically increasing.
	/// </param>
	/// <param name="maxIterations">The maximum number of iterations.</param>
	/// <returns>The approximate argument satisfying the target value.</returns>
	public static T Solve<T>(Func<T, T> function, T target, T lower, T upper, bool increasing, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);

		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);
		MathGuard.ThrowIfNotFinite(target);
		MathGuard.ThrowIfGreaterThan(lower, upper);
		MathGuard.ThrowIfNegativeOrZero(maxIterations);

		var lowerValue = function(lower);
		var upperValue = function(upper);

		if (T.IsNaN(lowerValue) || T.IsNaN(upperValue))
			return T.NaN;

		if (NumericUtils.Approximately(lowerValue, target, T.Zero))
			return lower;

		if (NumericUtils.Approximately(upperValue, target, T.Zero))
			return upper;

		var isIncreasing = increasing
			? NumericUtils.LessThan(target, lowerValue, T.Zero) || NumericUtils.GreaterThan(target, upperValue, T.Zero)
			: NumericUtils.GreaterThan(target, lowerValue, T.Zero) || NumericUtils.LessThan(target, upperValue, T.Zero);
		
		MathGuard.ThrowIfTrue(isIncreasing, MathGuardExceptionKind.Argument, nameof(target), "The target is not bracketed by the function values.");

		for (var i = 0; i < maxIterations; i++)
		{
			var middle = Midpoint(lower, upper);

			if (NumericUtils.Approximately(middle, lower, T.Zero) || NumericUtils.Approximately(middle, upper, T.Zero))
				return middle;

			var value = function(middle);

			if (T.IsNaN(value))
				return T.NaN;

			if (NumericUtils.Approximately(value, target, T.Zero))
				return middle;

			if (increasing ? NumericUtils.LessThan(value, target, T.Zero) : NumericUtils.GreaterThan(value, target, T.Zero))
				lower = middle;
			else
				upper = middle;
		}

		return Midpoint(lower, upper);
	}

	/// <summary>
	/// Finds the first integer in the specified interval
	/// that satisfies a monotonic predicate.
	/// </summary>
	[Pure]
	public static T LowerBound<T>(Func<T, bool> predicate, T lower, T upper) where T : IBinaryInteger<T>
	{
		MathGuard.ThrowIfNull(predicate);
		
		MathGuard.ThrowIfGreaterThan(lower, upper);
		MathGuard.ThrowIfArgumentInvalid(!predicate(upper), nameof(upper), "The upper bound must satisfy the predicate.");

		return LowerBoundBits(predicate, lower, upper);
	}
	
	/// <summary>
	/// Finds an upper approximation of the first point
	/// satisfying a monotonic predicate.
	/// </summary>
	[Pure]
	public static T LowerBound<T>(Func<T, bool> predicate, T lower, T upper, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(predicate);

		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);

		MathGuard.ThrowIfNegativeOrZero(maxIterations);
        MathGuard.ThrowIfGreaterThan(lower, upper);

		MathGuard.ThrowIfArgumentInvalid(!predicate(upper), nameof(upper), "The upper bound must satisfy the predicate.");

		if (predicate(lower))
			return lower;

		for (var i = 0; i < maxIterations; i++)
		{
			var middle = Midpoint(lower, upper);

			if (NumericUtils.Approximately(middle, lower, T.Zero) || NumericUtils.Approximately(middle, upper, T.Zero))
				break;

			if (predicate(middle))
				upper = middle;
			else
				lower = middle;
		}

		return upper;
	}
	
	/// <summary>
	/// Finds the lower boundary at which a monotonically
	/// increasing function reaches or exceeds the target value.
	/// </summary>
	public static T LowerBound<T>(Func<T, T> function, T target, T lower, T upper, int maxIterations) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);

		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);
		MathGuard.ThrowIfNotFinite(target);
		MathGuard.ThrowIfGreaterThan(lower, upper);
		MathGuard.ThrowIfNegativeOrZero(maxIterations);

		var lowerValue = function(lower);
		var upperValue = function(upper);

		if (T.IsNaN(lowerValue) || T.IsNaN(upperValue))
			return T.NaN;

		if (NumericUtils.GreaterThanOrEqual(lowerValue, target, T.Zero))
			return lower;

		MathGuard.ThrowIfLessThan(upperValue, target, MathGuardExceptionKind.Argument, nameof(target), "The target is not bracketed by the function values.");

		for (var i = 0; i < maxIterations; i++)
		{
			var middle = Midpoint(lower, upper);

			if (NumericUtils.Approximately(middle, lower, T.Zero) || NumericUtils.Approximately(middle, upper, T.Zero))
				break;

			var value = function(middle);

			if (T.IsNaN(value))
				return T.NaN;

			if (NumericUtils.LessThan(value, target, T.Zero))
				lower = middle;
			else
				upper = middle;
		}

		return upper;
	}
	
	/// <summary>
	/// Finds the smallest representable floating-point value
	/// satisfying a monotonic predicate.
	/// </summary>
	/// <remarks>
	/// The predicate must transition from false to true.
	/// Both boundaries must be finite; negative and positive values are supported.
	/// </remarks>
	[Pure]
	public static T LowerBoundRepresentable<T>(Func<T, bool> predicate, T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(predicate);

		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);
		MathGuard.ThrowIfGreaterThan(lower, upper);

		lower = T.IsZero(lower) ? T.Zero : lower;
		upper = T.IsZero(upper) ? T.Zero : upper;

		MathGuard.ThrowIfArgumentInvalid(!predicate(upper), nameof(upper), "The upper bound must satisfy the predicate.");

		if (predicate(lower))
			return lower;

		if (typeof(T) == typeof(double))
			return LowerBoundDouble(predicate, lower, upper);

		if (typeof(T) == typeof(float))
			return LowerBoundSingle(predicate, lower, upper);

		if (typeof(T) == typeof(Half))
			return LowerBoundHalf(predicate, lower, upper);

		return LowerBoundFloatingPoint(predicate, lower, upper);
	}
	
	/// <summary>
	/// Searches for the first representable floating-point value
	/// using arithmetic bisection.
	/// </summary>
	[Pure]
	private static T LowerBoundFloatingPoint<T>(Func<T, bool> predicate, T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		while (NumericUtils.LessThan(T.BitIncrement(lower), upper, T.Zero))
		{
			var middle = Midpoint(lower, upper);

			if (NumericUtils.LessThanOrEqual(middle, lower, T.Zero))
				middle = T.BitIncrement(lower);
			else if (NumericUtils.GreaterThanOrEqual(middle, upper, T.Zero))
				middle = T.BitDecrement(upper);

			if (predicate(middle))
				upper = middle;
			else
				lower = middle;
		}

		return upper;
	}
	
	[Pure]
	private static T LowerBoundDouble<T>(Func<T, bool> predicate, T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		const ulong sign = 1UL << 63;
		
		var lo = ToOrderedBits(BitConverter.DoubleToUInt64Bits(double.CreateChecked(lower)), sign);
		var hi = ToOrderedBits(BitConverter.DoubleToUInt64Bits(double.CreateChecked(upper)), sign);
		var result = LowerBoundBits(bits => predicate(T.CreateChecked(BitConverter.UInt64BitsToDouble(FromOrderedBits(bits, sign)))), lo, hi);
		var value = T.CreateChecked(BitConverter.UInt64BitsToDouble(FromOrderedBits(result, sign)));
		
		return T.IsZero(value) ? T.Zero : value;
	}

	[Pure]
	private static T LowerBoundSingle<T>(Func<T, bool> predicate, T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		const uint sign = 1U << 31;
		
		var lo = ToOrderedBits(BitConverter.SingleToUInt32Bits(float.CreateChecked(lower)), sign);
		var hi = ToOrderedBits(BitConverter.SingleToUInt32Bits(float.CreateChecked(upper)), sign);
		var result = LowerBoundBits(bits => predicate(T.CreateChecked(BitConverter.UInt32BitsToSingle(FromOrderedBits(bits, sign)))), lo, hi);
		var value = T.CreateChecked(BitConverter.UInt32BitsToSingle(FromOrderedBits(result, sign)));
	
		return T.IsZero(value) ? T.Zero : value;
	}

	[Pure]
	private static T LowerBoundHalf<T>(Func<T, bool> predicate, T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		const ushort sign = 1 << 15;
		
		var lo = ToOrderedBits(BitConverter.HalfToUInt16Bits(Half.CreateChecked(lower)), sign);
		var hi = ToOrderedBits(BitConverter.HalfToUInt16Bits(Half.CreateChecked(upper)), sign);
		var result = LowerBoundBits(bits => predicate(T.CreateChecked(BitConverter.UInt16BitsToHalf(FromOrderedBits(bits, sign)))), lo, hi);
		var value = T.CreateChecked(BitConverter.UInt16BitsToHalf(FromOrderedBits(result, sign)));
		
		return T.IsZero(value) ? T.Zero : value;
	}
	
	// Reverse negative bit patterns and flip the sign bit for non-negative values.
	// This makes unsigned ordering match numeric ordering across the sign boundary.
	private static TBits ToOrderedBits<TBits>(TBits bits, TBits sign) where TBits : IBinaryInteger<TBits>
		=> (bits & sign) != TBits.Zero ? ~bits : bits ^ sign;

	private static TBits FromOrderedBits<TBits>(TBits bits, TBits sign) where TBits : IBinaryInteger<TBits>
		=> (bits & sign) != TBits.Zero ? bits ^ sign : ~bits;

	/// <summary>
	/// Performs an integer lower-bound search
	/// over a previously validated interval.
	/// </summary>
	[Pure]
	private static T LowerBoundBits<T>(Func<T, bool> predicate, T lower, T upper) where T : IBinaryInteger<T>
	{
		while (lower < upper)
		{
			var middle = (lower & upper) + ((lower ^ upper) >> 1);

			if (predicate(middle))
				upper = middle;
			else
				lower = middle + T.One;
		}

		return lower;
	}
	
	/// <summary>
	/// Calculates the midpoint of an interval while avoiding overflow.
	/// </summary>
	private static T Midpoint<T>(T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		var half = Fractions<T>.Half;

		return T.IsNegative(lower) == T.IsNegative(upper)
			? lower + (upper - lower) * half
			: lower * half + upper * half;
	}
}