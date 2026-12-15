using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

/// <summary>Generates random samples from the logarithmic series distribution on positive integers.</summary>
public static class LogarithmicSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal p)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, TReal.One);
		
		return TInteger.CreateChecked(SampleCore(random, double.CreateChecked(p)));
	}

	private static double SampleCore(IRandom random, double p)
	{
		var v = UniformSampler.NextOpenUnit(random);

		if (v >= p)
			return 1.0;

		var u = UniformSampler.NextOpenUnit(random);
		var logComplement = double.LogP1(-p);
		var q = -double.ExpM1(u * logComplement);

		if (v <= q * q)
			return 1.0 + Math.Floor(Math.Log(v) / Math.Log(q));

		return v >= q ? 1.0 : 2.0;
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<TInteger, TReal>(IRandom random, TReal p, Span<TInteger> destination)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, TReal.One);
		
		var probability = double.CreateChecked(p);

		for (var i = 0; i < destination.Length; i++)
			destination[i] = TInteger.CreateChecked(SampleCore(random, probability));
	}
}
