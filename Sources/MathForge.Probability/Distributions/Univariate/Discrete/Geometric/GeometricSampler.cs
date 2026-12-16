using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Geometric;

/// <summary>Generates random samples from the number of trials up to and including the first success.</summary>
public static class GeometricSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotProbability(probability);
		MathArgumentException.ThrowIfNegativeOrZero(probability);

		if (probability == TReal.One)
			return TInteger.One;

		var failures = SampleFailuresCore(random, probability);

		return TInteger.CreateChecked(failures + BigInteger.One);
	}

	/// <summary>Draws the number of failures preceding the first success.</summary>
	public static TInteger SampleFailures<TInteger>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotProbability(probability);
		MathArgumentException.ThrowIfNegativeOrZero(probability);

		if (probability == TReal.One)
			return TInteger.Zero;

		return TInteger.CreateChecked(SampleFailuresCore(random, probability));
	}

	private static BigInteger SampleFailuresCore(IRandom random, TReal probability)
	{
		var u = UniformSampler.NextOpenUnit<TReal>(random);
		var logQ = TReal.LogP1(-probability);
		var result = TReal.Floor(TReal.Log(u) / logQ);

		if (!TReal.IsFinite(result) || result > Floats<TReal>.MaxSafeInteger)
			throw new OverflowException("Sample exceeds the numerical range.");

		return BigInteger.CreateChecked(result);
	}

	#endregion
}
