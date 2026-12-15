using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.Geometric;

/// <summary>Generates random samples from the number of trials up to and including the first success.</summary>
public static class GeometricSampler
{
	#region Sampling

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotProbability(probability);
		MathArgumentException.ThrowIfNegativeOrZero(probability);
		
		if (probability == TReal.One)
			return TInteger.One;

		var failures = SampleFailuresCore(random, double.CreateChecked(probability));

		return TInteger.CreateChecked(failures + BigInteger.One);
	}

	/// <summary>Draws the number of failures preceding the first success.</summary>
	public static TInteger SampleFailures<TInteger, TReal>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotProbability(probability);
		MathArgumentException.ThrowIfNegativeOrZero(probability);
		
		if (probability == TReal.One)
			return TInteger.Zero;

		return TInteger.CreateChecked(SampleFailuresCore(random, double.CreateChecked(probability)));
	}

	private static BigInteger SampleFailuresCore(IRandom random, double probability)
	{
		var u = UniformSampler.NextOpenUnit(random);
		var logQ = double.LogP1(-probability);
		var result = Math.Floor(Math.Log(u) / logQ);

		if (!double.IsFinite(result) || result > 9_007_199_254_740_991.0)
			throw new OverflowException("Sample exceeds the numerical range.");

		return new BigInteger(result);
	}

	#endregion
}
