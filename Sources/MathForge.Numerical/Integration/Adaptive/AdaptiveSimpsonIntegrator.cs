using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Integration.Adaptive;

[UsedImplicitly]
public static class AdaptiveSimpsonIntegrator
{
	[Pure]
	public static T Integrate<T>(Func<T, T> function, T lower, T upper, T tolerance, int maxDepth = 24)
		where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);

		MathGuard.ThrowIfNotFinite(tolerance);
		MathGuard.ThrowIfNegativeOrZero(tolerance);
        MathGuard.ThrowIfNegative(maxDepth);

        MathGuard.ThrowIfNotFinite(lower);
        MathGuard.ThrowIfNotFinite(upper);

		if (NumericUtils.Approximately(lower, upper, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThan(lower, upper, T.Zero))
			return -Integrate(function, upper, lower, tolerance, maxDepth);
       
		var middle = T.Lerp(lower, upper, Fractions<T>.Half);

		var fa = function(lower);
		var fm = function(middle);
		var fb = function(upper);

		var whole = Simpson(lower, upper, fa, fm, fb);

		return IntegrateCore(function, lower, upper, fa, fm, fb, whole, tolerance, maxDepth);
	}

	private static T IntegrateCore<T>(Func<T, T> function, T a, T b, T fa, T fm, T fb, T whole, T tolerance, int depth)
		where T : IFloatingPointIeee754<T>
	{
		var half = Fractions<T>.Half;
		var fifteen = Numbers<T>.Fifteen;

		var m = T.Lerp(a, b, half);
		var lm = T.Lerp(a, m, half);
		var rm = T.Lerp(m, b, half);

		if (NumericUtils.Approximately(lm, a, T.Zero) || NumericUtils.Approximately(lm, m, T.Zero) || NumericUtils.Approximately(rm, m, T.Zero) || NumericUtils.Approximately(rm, b, T.Zero))
			return whole;

		var flm = function(lm);
		var frm = function(rm);

		var left = Simpson(a, m, fa, flm, fm);
		var right = Simpson(m, b, fm, frm, fb);

		var sum = left + right;
		var delta = sum - whole;

		if (depth == 0 || NumericUtils.LessThanOrEqual(T.Abs(delta), fifteen * tolerance, T.Zero))
			return sum + delta / fifteen;

		return IntegrateCore(function, a, m, fa, flm, fm, left, tolerance * half, depth - 1)
		       +
		       IntegrateCore(function, m, b, fm, frm, fb, right, tolerance * half, depth - 1);
	}

	private static T Simpson<T>(T a, T b, T fa, T fm, T fb) where T : IFloatingPointIeee754<T> 
		=> (b - a) / Numbers<T>.Six * (fa + Numbers<T>.Four * fm + fb);
}