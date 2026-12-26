using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.GaussKuzmin;

/// <summary>Generates random samples from the Gauss–Kuzmin law of continued fraction digits.</summary>
public static class GaussKuzminSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		var u = UniformSampler.NextOpenUnit<TReal>(random);

		return GaussKuzminFunctions.QuantileFromSurvival<TInteger, TReal>(u);
	}
}
