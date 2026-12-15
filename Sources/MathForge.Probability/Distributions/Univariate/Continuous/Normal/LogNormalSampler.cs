using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from a positive variable whose natural logarithm is normally distributed.</summary>
internal static class LogNormalSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random, T location, T scale) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(location);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		var z = StandardNormalSampler.Sample<double>(random);

		var result = LogNormalFunctions<double>.TransformNormal(
			double.CreateChecked(location),
			double.CreateChecked(scale),
			z);

		return T.CreateSaturating(result);
	}
}
