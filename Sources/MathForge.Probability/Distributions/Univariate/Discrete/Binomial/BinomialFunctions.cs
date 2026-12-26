using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Provides probability and moment functions for the binomial distribution.
/// </summary>
public static partial class BinomialFunctions
{
	/// <summary>
	/// Calculates all modes of the distribution.
	/// </summary>
	[Pure]
	public static int[] GetModes<T>(int n, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		
		if (n == 0 || T.IsZero(p))
			return [0];

		if (NumericUtils.AreEqual(p, T.One))
			return [n];

		var location = (T.CreateChecked(n) + T.One) * p;
		var mode = int.CreateSaturating(T.Floor(location));

		if (T.IsInteger(location) && mode > 0 && mode <= n)
			return [mode - 1, mode];

		return [Math.Clamp(mode, 0, n)];
	}
}
