using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

/// <summary>Generates random samples from the logarithmic series distribution on positive integers.</summary>
public static class LogarithmicSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal p) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, TReal.One);

		return TInteger.CreateChecked(SampleCore(random, p));
	}

	private static TReal SampleCore(IRandom random, TReal p)
	{
		var v = UniformSampler.NextOpenUnit<TReal>(random);

		if (NumericUtils.GreaterThanOrEqual(v, p))
			return TReal.One;

		var u = UniformSampler.NextOpenUnit<TReal>(random);
		var logComplement = TReal.LogP1(-p);
		var q = -TReal.ExpM1(u * logComplement);

		if (NumericUtils.LessThanOrEqual(v, q * q))
			return TReal.One + TReal.Floor(TReal.Log(v) / TReal.Log(q));

		return NumericUtils.GreaterThanOrEqual(v, q) ? TReal.One : Numbers<TReal>.Two;
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<TInteger>(IRandom random, TReal p, Span<TInteger> destination) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegativeOrZero(p);
		MathGuard.ThrowIfGreaterThanOrEqual(p, TReal.One);

		var probability = p;

		for (var i = 0; i < destination.Length; i++)
			destination[i] = TInteger.CreateChecked(SampleCore(random, probability));
	}
}
