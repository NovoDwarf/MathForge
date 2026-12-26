using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Stable;

/// <summary>Generates random samples from the Lévy location-scale distribution.</summary>
internal static class LevySampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T location, T scale)
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(location);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		T z;

		do
		{
			z = StandardNormalSampler<T>.Sample(random);
		}
		while (NumericUtils.AreEqual(z, T.Zero));

		var result = LevyFunctions<T>.TransformNormal(location, scale, T.Log(scale), z);

		return result;
	}
}
