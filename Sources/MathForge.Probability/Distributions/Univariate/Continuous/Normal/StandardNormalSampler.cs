using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from the standard normal distribution.</summary>
public static class StandardNormalSampler<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample(IRandom random)
		=> SamplePair(random).X;

	/// <summary>Draws two samples from the same random transformation.</summary>
	public static (T X, T Y) SamplePair(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		var u1 = UniformSampler.NextOpenUnit<T>(random);
		var u2 = random.NextFloatingPoint<T>();

		var radius = T.Sqrt(-Numbers<T>.Two * T.Log(u1));
		var angle = T.Tau * u2;

		var (sin, cos) = T.SinCos(angle);

		return (radius * cos, radius * sin);
	}
}
