using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Generates random samples from the generalized beta distribution of the first kind.</summary>
internal static class GeneralizedBetaFirstKindSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T alpha, T beta, T p, T scale) where T : IFloatingPointIeee754<T>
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

		var doubleAlpha = double.CreateChecked(alpha);
		var doubleBeta = double.CreateChecked(beta);
		var doubleP = double.CreateChecked(p);
		var doubleScale = double.CreateChecked(scale);

		if (doubleAlpha * doubleP == 1.0 && doubleBeta == 1.0)
			return scale * random.NextFloatingPoint<T>();

		var value = BetaSampler.Sample(random, doubleAlpha, doubleBeta);
		var result = GeneralizedBetaFirstKindFunctions<double>.TransformBeta(value, doubleP, doubleScale);

		return T.CreateSaturating(result);
	}
}
