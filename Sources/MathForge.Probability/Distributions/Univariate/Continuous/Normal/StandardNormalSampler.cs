using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Generates random samples from the standard normal distribution.</summary>
public static class StandardNormalSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static double Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		var u1 = UniformSampler.NextOpenUnit(random);
		var u2 = random.NextDouble();

		return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(Math.Tau * u2);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static T Sample<T>(IRandom random) where T : IFloatingPointIeee754<T>
		=> T.CreateChecked(Sample(random));

	/// <summary>Draws two samples from the same random transformation.</summary>
	public static (T X, T Y) SamplePair<T>(IRandom random) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);

		var u1 = UniformSampler.NextOpenUnit(random);
		var u2 = random.NextDouble();

		var radius = Math.Sqrt(-2.0 * Math.Log(u1));
		var angle = Math.Tau * u2;

		var (sin, cos) = Math.SinCos(angle);

		return (T.CreateChecked(radius * cos), T.CreateChecked(radius * sin));
	}
}
