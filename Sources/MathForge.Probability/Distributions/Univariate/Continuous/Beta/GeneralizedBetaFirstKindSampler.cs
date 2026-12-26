using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Generates random samples from the generalized beta distribution of the first kind.</summary>
internal static class GeneralizedBetaFirstKindSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T alpha, T beta, T p, T scale)
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNegativeOrZero(alpha);

		MathGuard.ThrowIfNotFinite(beta);
		MathGuard.ThrowIfNegativeOrZero(beta);

		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		if (NumericUtils.AreEqual(alpha * p, T.One) && NumericUtils.AreEqual(beta, T.One))
			return scale * random.NextFloatingPoint<T>();

		var value = BetaSampler<T>.Sample(random, alpha, beta);
		var result = GeneralizedBetaFirstKindFunctions<T>.TransformBeta(value, p, scale);

		return result;
	}
}
