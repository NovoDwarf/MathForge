using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Integration.Adaptive;

/// <summary>Integrates a scalar function by subdividing intervals according to the Simpson error estimate.</summary>
public static class AdaptiveSimpsonIntegrator
{
	/// <summary>Integrates a scalar function by subdividing intervals according to the Simpson error estimate.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	/// <param name="function">Function to integrate.</param>
	/// <param name="lower">Lower integration limit.</param>
	/// <param name="upper">Upper integration limit.</param>
	/// <param name="tolerance">Positive absolute error target used for adaptive subdivision.</param>
	/// <param name="maxDepth">Maximum subdivision depth.</param>
	/// <returns>The integral estimate at the requested tolerance or subdivision limit.</returns>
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

		if (NumericUtils.AreEqual(lower, upper))
			return T.Zero;

		if (NumericUtils.GreaterThan(lower, upper))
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

		if (NumericUtils.AreEqual(lm, a) || NumericUtils.AreEqual(lm, m) || NumericUtils.AreEqual(rm, m) || NumericUtils.AreEqual(rm, b))
			return whole;

		var flm = function(lm);
		var frm = function(rm);

		var left = Simpson(a, m, fa, flm, fm);
		var right = Simpson(m, b, fm, frm, fb);

		var sum = left + right;
		var delta = sum - whole;

		if (depth == 0 || NumericUtils.LessThanOrEqual(T.Abs(delta), fifteen * tolerance))
			return sum + delta / fifteen;

		return IntegrateCore(function, a, m, fa, flm, fm, left, tolerance * half, depth - 1)
		       +
		       IntegrateCore(function, m, b, fm, frm, fb, right, tolerance * half, depth - 1);
	}

	private static T Simpson<T>(T a, T b, T fa, T fm, T fb) where T : IFloatingPointIeee754<T> 
		=> (b - a) / Numbers<T>.Six * (fa + Numbers<T>.Four * fm + fb);
}