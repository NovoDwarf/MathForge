using MathForge.Numerics.Exceptions;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.IdealSoliton;

/// <summary>Evaluates probability functions for the ideal soliton degree distribution.</summary>
public static class IdealSolitonFunctions
{
	private const long MaximumSupportedK = 9_007_199_254_740_991L;

	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static double ProbabilityMass(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		if (x < 1 || x > k)
			return 0.0;

		if (x == 1)
			return 1.0 / k;

		return (1.0 / x) / (x - 1);
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static double LogProbabilityMass(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		if (x < 1 || x > k)
			return double.NegativeInfinity;

		if (x == 1)
			return -Math.Log(k);

		return -Math.Log(x) - Math.Log(x - 1);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static double CumulativeDistribution(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		if (x < 1)
			return 0.0;

		if (x >= k)
			return 1.0;

		if (x == 1)
			return 1.0 / k;

		return 1.0 - SurvivalFunction(x, k);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static double LogCumulativeDistribution(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		if (x < 1)
			return double.NegativeInfinity;

		if (x >= k)
			return 0.0;

		if (x == 1)
			return -Math.Log(k);

		return double.LogP1(-SurvivalFunction(x, k));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static long Quantile(double p, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == 0.0 || k == 1)
			return 1;

		if (p == 1.0)
			return k;

		if (p <= 1.0 / k)
			return 1;

		var survival = 1.0 - p;
		var estimate = Math.Ceiling(1.0 / (survival + 1.0 / k));
		var result = Math.Clamp((long)estimate, 1L, k);

		// Correct rounding near discrete boundaries.
		bool Reached(long x)
		{
			return p <= 0.5
				? CumulativeDistribution(x, k) >= p
				: SurvivalFunction(x, k) <= survival;
		}

		if (Reached(result) && (result == 1 || !Reached(result - 1)))
			return result;
		
		// Numerical fallback.
		var low = 1L;
		var high = k;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			if (Reached(middle))
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static double SurvivalFunction(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		if (x < 1)
			return 1.0;

		if (x >= k)
			return 0.0;

		return ((double)(k - x) / k) / x;
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static double LogSurvivalFunction(long x, long k)
	{ 
		MathArgumentException.ThrowIfNegativeOrZero(k); 
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);

		if (x < 1)
			return 0.0;

		if (x >= k)
			return double.NegativeInfinity;

		return Math.Log(k - x) - Math.Log(k) - Math.Log(x);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static double HazardFunction(long x, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);

		if (x < 1 || x > k)
			return double.NaN;

		if (x == 1)
			return 1.0 / k;

		if (x == k)
			return 1.0;

		return ((double)k / x) / (k - x + 1);
	}

	#endregion

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<double> CalculateMoments(long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		
		switch (k)
		{
			case 1: return UnivariateMoments.MeanOne;
			case 2: return new UnivariateMoments<double>(1.5, 0.25, 0.0, -2.0);
		}

		var m1 = RawMoment(1, k);
		var m2 = RawMoment(2, k);
		var m3 = RawMoment(3, k);
		var m4 = RawMoment(4, k);

		var meanSquared = m1 * m1;

		var variance = Math.FusedMultiplyAdd(
			-m1, m1, m2);

		var thirdCentralMoment =
			m3
			- 3.0 * m1 * m2
			+ 2.0 * meanSquared * m1;

		var fourthCentralMoment =
			m4
			- 4.0 * m1 * m3
			+ 6.0 * meanSquared * m2
			- 3.0 * meanSquared * meanSquared;

		var skewness =
			thirdCentralMoment
			/ variance
			/ Math.Sqrt(variance);

		var excessKurtosis =
			fourthCentralMoment
			/ variance
			/ variance
			- 3.0;

		return new UnivariateMoments<double>(
			Mean: m1,
			Variance: variance,
			Skewness: skewness,
			ExcessKurtosis: excessKurtosis);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static double RawMoment(int order, long k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);
		MathArgumentException.ThrowIfGreaterThan(k, MaximumSupportedK);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || k == 1)
			return 1.0;

		var n = (double)k;
		var mean = HarmonicNumber.Calculate(k);

		return order switch
		{
			1 => mean,
			2 => mean + n - 1.0,
			3 => mean + (n - 1.0) * (n + 4.0) / 2.0,
			4 => mean + (n - 1.0) * (2.0 * n * n + 5.0 * n + 18.0) / 6.0,
			_ => CalculateRawMoment(order, k)
		};
	}

	private static double CalculateRawMoment(int order, long k)
	{
		var sum = new CompensatedSum<double>();

		sum.Add(1.0 / k);

		for (var x = 2L; x <= k; x++)
		{
			var logTerm = (order - 1.0) * Math.Log(x) - Math.Log(x - 1);
			var term = Math.Exp(logTerm);

			if (double.IsPositiveInfinity(term))
				return double.PositiveInfinity;

			sum.Add(term);
		}

		return sum.Value;
	}

	#endregion
}
