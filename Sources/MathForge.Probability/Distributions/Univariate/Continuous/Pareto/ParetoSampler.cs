using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Pareto;

/// <summary>Generates random samples from the Pareto distribution with a positive lower bound.</summary>
internal static class ParetoSampler<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random, T shape, T scale)
	{
		var exponent = ExponentialSampler.Sample(random, shape);
		var factor = T.Exp(exponent);
		var result = T.IsFinite(factor)
			? scale * factor
			: T.Exp(T.Log(scale) + exponent);

		return result;
	}
}
