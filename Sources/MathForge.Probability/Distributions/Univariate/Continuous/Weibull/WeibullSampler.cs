using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Weibull;

/// <summary>Generates random samples from the Weibull distribution parameterized by shape and scale.</summary>
internal static class WeibullSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T shape, T scale)
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		var value = ExponentialSampler.Sample<T>(random);
		var result = WeibullFunctions<T>.TransformExponential(value, shape, scale, T.Log(scale));

		return result;
	}
}
