using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.RootFinding;

/// <summary>
/// Provides exponential search algorithms for locating
/// intervals containing monotonic predicate transitions.
/// </summary>
public static class ExponentialSearch
{
	/// <summary>
	/// Finds a non-negative interval containing the first
	/// transition of a monotonic predicate from false to true.
	/// </summary>
	[Pure]
	public static (T Lower, T Upper) Bracket<T>(Func<T, bool> predicate, T initialUpper) where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
	{
		MathGuard.ThrowIfNull(predicate);

		MathGuard.ThrowIfNotFinite(initialUpper);
		MathGuard.ThrowIfNegativeOrZero(initialUpper);

		if (predicate(T.Zero))
			return (T.Zero, T.Zero);

		var lower = T.Zero;
		var upper = initialUpper;

		var maximumHalf = T.MaxValue * Fractions<T>.Half;

		while (!predicate(upper))
		{
			lower = upper;

			if (NumericUtils.GreaterThanOrEqual(upper, maximumHalf, T.Zero))
			{
				upper = T.MaxValue;

				return predicate(upper)
					? (lower, upper)
					: (upper, T.PositiveInfinity);
			}

			upper *= Numbers<T>.Two;
		}

		return (lower, upper);
	}
	
	/// <summary>
	/// Finds a non-negative integer interval containing the first
	/// transition of a monotonic predicate from false to true.
	/// </summary>
	/// <exception cref="OverflowException">
	/// The predicate is not satisfied within the specified range.
	/// </exception>
	[Pure]
	public static (T Lower, T Upper) Bracket<T>(Func<T, bool> predicate, T initialUpper, T maximum) where T : IBinaryInteger<T>
	{
		MathGuard.ThrowIfNull(predicate);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(initialUpper, T.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximum, initialUpper);

        if (predicate(T.Zero))
			return (T.Zero, T.Zero);

		var lower = T.Zero;
		var upper = initialUpper;

		while (!predicate(upper))
		{
			MathGuard.ThrowIfEquals(upper, maximum, MathGuardExceptionKind.Overflow, null, "The search exceeds the specified range.");

			lower = upper;
			upper = upper > maximum - upper ? maximum : upper + upper;
		}

		return (lower, upper);
	}
}