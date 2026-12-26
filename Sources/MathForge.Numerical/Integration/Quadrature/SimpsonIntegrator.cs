using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Integration.Quadrature;

[UsedImplicitly]
public static class SimpsonIntegrator
{
	[Pure]
	public static T Integrate<T>(Func<T, T> function, T lower, T upper, int intervals = 1024) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);

		MathGuard.ThrowIfNegativeOrZero(intervals);
		MathGuard.ThrowIfOdd(intervals);
		MathGuard.ThrowIfNotFinite(lower);
		MathGuard.ThrowIfNotFinite(upper);
		
		if (NumericUtils.Approximately(lower, upper, T.Zero))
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