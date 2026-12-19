using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from a positive variable whose natural logarithm is normally distributed.</summary>
internal static class LogNormalSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T location, T scale)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(location);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		var z = StandardNormalSampler<T>.Sample(random);
		var result = LogNormalFunctions<T>.TransformNormal(location, scale, z);

		return result;
	}
}
