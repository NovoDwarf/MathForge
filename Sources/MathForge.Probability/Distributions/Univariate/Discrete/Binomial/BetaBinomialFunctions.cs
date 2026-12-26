using System.Numerics;
using MathForge.Numerical.Stability;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Provides probability and moment functions for the
/// beta-binomial distribution.
/// </summary>
public static partial class BetaBinomialFunctions
{
	#region Modality

	/// <summary>Calculates the modes of the distribution.</summary>
	/// <remarks>
	/// An empty array indicates that every support point is a mode.
	/// </remarks>
	[Pure]
	public static int[] GetModes<T>(int n, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		
		switch (n)
		{
			case 0: return [0];
			case 1 when NumericUtils.AreEqual(alpha, beta): return [0, 1];
			case 1: return NumericUtils.GreaterThan(alpha, beta) ? [1] : [0];
		}

		if (NumericUtils.AreEqual(alpha, T.One) && NumericUtils.AreEqual(beta, T.One))
			return [];

		if (NumericUtils.LessThanOrEqual(alpha, T.One) && NumericUtils.GreaterThanOrEqual(beta, T.One))
			return [0];

		if (NumericUtils.GreaterThanOrEqual(alpha, T.One) && NumericUtils.LessThanOrEqual(beta, T.One))
			return [n];

		if (NumericUtils.LessThan(alpha, T.One) && NumericUtils.LessThan(beta, T.One))
		{
			if (NumericUtils.AreEqual(alpha, beta))
				return [0, n];

			return NumericUtils.LessThan(alpha, beta) ? [0] : [n];
		}

		var ratio = RatioMath.FractionOfSum(alpha - T.One, beta - T.One);
		var location = (T.CreateChecked(n) + T.One) * ratio;
		var mode = Math.Clamp(int.CreateSaturating(T.Floor(location)), 0, n);

		if (mode > 0)
		{
			var comparisonP = CompareAdjacentMasses(n, mode - 1, alpha, beta);

			switch (comparisonP)
			{
				case 0: return [mode - 1, mode];
				case < 0: return [mode - 1];
			}
		}

		if (mode >= n)
			return [mode];

		var comparisonN = CompareAdjacentMasses(n, mode, alpha, beta);

		return comparisonN switch
		{
			0 => [mode, mode + 1],
			> 0 => [mode + 1],
			_ => [mode]
		};
	}

	private static int CompareAdjacentMasses<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var a = alpha - T.One;
		var b = beta - T.One;

		var scale = T.Max(a, b);

		var left = T.CreateChecked(n - k) * (a / scale);
		var right = T.CreateChecked(k + 1) * (b / scale);

		return left.CompareTo(right);
	}

	#endregion
}
