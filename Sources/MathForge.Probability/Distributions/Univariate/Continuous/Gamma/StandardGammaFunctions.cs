using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>
/// Provides probability, moment and entropy functions
/// for the standard gamma distribution.
/// </summary>
public static partial class StandardGammaFunctions
{
	private const int QuantileIterations = 2200;

	private static void ValidateShape<T>(T shape) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);
	}

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The threshold for asymptotic approximations.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);

		/// <summary>The first entropy coefficient (-1/3).</summary>
		public static readonly T EntropyC1 = -T.One / Numbers<T>.Three;

		/// <summary>The second entropy coefficient (-1/12).</summary>
		public static readonly T EntropyC2 = -T.One / T.CreateChecked(12);

		/// <summary>The third entropy coefficient (-1/90).</summary>
		public static readonly T EntropyC3 = -T.One / T.CreateChecked(90);

		/// <summary>The fourth entropy coefficient (1/120).</summary>
		public static readonly T EntropyC4 = T.One / T.CreateChecked(120);

		/// <summary>The fifth entropy coefficient (1/210).</summary>
		public static readonly T EntropyC5 = T.One / T.CreateChecked(210);
	}
}
