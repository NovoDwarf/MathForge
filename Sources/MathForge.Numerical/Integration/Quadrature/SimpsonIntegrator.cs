using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Integration.Quadrature;

/// <summary>Approximates a definite integral with Simpson's rule.</summary>
public static class SimpsonIntegrator
{
	/// <summary>Approximates a definite integral with Simpson's rule.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	/// <param name="function">Function to integrate.</param>
	/// <param name="lower">Lower integration limit.</param>
	/// <param name="upper">Upper integration limit.</param>
	/// <param name="intervals">Positive even number of equal subintervals.</param>
	/// <returns>The signed integral estimate, or zero for coincident limits.</returns>
	/// <exception cref="System.ArgumentOutOfRangeException">The interval count is odd or not positive, or a limit is nonfinite.</exception>
	[Pure]
	public static T Integrate<T>(Func<T, T> function, T lower, T upper, int intervals = 1024) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);
		MathGuard.ThrowIfNegativeOrZero(intervals);
		MathGuard.ThrowIfOdd(intervals);
		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);
		
		if (NumericUtils.AreEqual(lower, upper))
			return T.Zero;

		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var four = Numbers<T>.Four;

		var h = (upper - lower) / T.CreateChecked(intervals);
		var sum = function(lower) + function(upper);

		for (var i = 1; i < intervals; i++)
		{
			var x = lower + h * T.CreateChecked(i);
			var weight = i % 2 == 0 ? two : four;

			sum += weight * function(x);
		}

		return h / three * sum;
	}
}