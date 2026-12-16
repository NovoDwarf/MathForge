using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Generates random samples from the generalized beta distribution of the first kind.</summary>
internal static class GeneralizedBetaFirstKindSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T alpha, T beta, T p, T scale)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		if (alpha * p == T.One && beta == T.One)
			return scale * random.NextFloatingPoint<T>();

		var value = BetaSampler<T>.Sample(random, alpha, beta);
		var result = GeneralizedBetaFirstKindFunctions<T>.TransformBeta(value, p, scale);

		return result;
	}
}
