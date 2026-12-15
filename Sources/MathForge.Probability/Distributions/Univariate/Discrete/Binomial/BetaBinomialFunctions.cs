using System.Numerics;
using MathForge.Numerical.Stability;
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
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		
		switch (n)
		{
			case 0: return [0];
			case 1 when alpha == beta: return [0, 1];
			case 1: return alpha > beta ? [1] : [0];
		}

		if (alpha == T.One && beta == T.One)
			return [];

		if (alpha <= T.One && beta >= T.One)
			return [0];

		if (alpha >= T.One && beta <= T.One)
			return [n];

		if (alpha < T.One && beta < T.One)
		{
			if (alpha == beta)
				return [0, n];

			return alpha < beta ? [0] : [n];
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
