using MathForge.Numerics.Exceptions;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for a finite power law on ranks starting at one.</summary>
public static class ZipfFunctions
{
	#region Probability Functions

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static double LogProbabilityMass(long x, long n, double s, double logNormalization)
	{
		if (x < 1 || x > n)
			return double.NegativeInfinity;

		return -s * Math.Log(x) - logNormalization;
	}

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static double ProbabilityMass(long x, long n, double s, double normalization)
	{
		return Math.Exp(LogProbabilityMass(x, n, s, Math.Log(normalization)));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static double CumulativeDistribution(long x, long n, double s, double normalization)
	{
		if (x < 1)
			return 0.0;

		if (x >= n)
			return 1.0;

		var result = GeneralizedHarmonicNumber.Calculate(x, s) / normalization;

		return Math.Clamp(result, 0.0, 1.0);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static double LogCumulativeDistribution(long x, long n, double s, double normalization)
	{
		if (x < 1)
			return double.NegativeInfinity;

		if (x >= n)
			return 0.0;

		var cdf = CumulativeDistribution(x, n, s, normalization);

		if (cdf <= 0.5)
			return Math.Log(cdf);

		return double.LogP1(-SurvivalFunction(x, n, s, normalization));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static long Quantile(double p, long n, double s, double normalization)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == 0.0 || n == 1)
			return 1;

		if (p == 1.0)
			return n;

		if (p <= 1.0 / normalization)
			return 1;

		var upperTail = p > 0.5;
		var target = upperTail ? double.LogP1(-p) : Math.Log(p);

		var low = 1L;
		var high = n;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			var reached = upperTail
				? LogSurvivalFunction(middle, n, s, normalization) <= target
				: LogCumulativeDistribution(middle, n, s, normalization) >= target;

			if (reached)
				high = middle;
			else
				low = middle + 1;
		}

		return low;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static double SurvivalFunction(long x, long n, double s, double normalization)
	{
		return Math.Exp(LogSurvivalFunction(x, n, s, normalization));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static double LogSurvivalFunction(long x, long n, double s, double normalization)
	{
		if (x < 1)
			return 0.0;

		if (x >= n)
			return double.NegativeInfinity;

		var logTail = GeneralizedHarmonicNumber.LogSumRange(x + 1, n, s);

		return Math.Min(0.0, logTail - Math.Log(normalization));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static double HazardFunction(long x, long n, double s)
	{
		if (x < 1 || x > n)
			return double.NaN;

		if (x == n)
			return 1.0;

		var logMass = -s * Math.Log(x);
		var logTail = GeneralizedHarmonicNumber.LogSumRange(x, n, s);

		return Math.Exp(Math.Min(0.0, logMass - logTail));
	}

	#endregion

	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<double> CalculateMoments(long n, double s, double normalization)
	{
		if (n == 1)
			return new UnivariateMoments<double>(1.0, 0.0, double.NaN, double.NaN);

		var m1 = RawMoment(1, n, s, normalization);
		var m2 = RawMoment(2, n, s, normalization);
		var m3 = RawMoment(3, n, s, normalization);
		var m4 = RawMoment(4, n, s, normalization);

		var meanSquared = m1 * m1;

		var variance = Math.FusedMultiplyAdd(
			-m1, m1, m2);

		// Raw moments can lose precision when
		// the distribution is concentrated at one.
		if (variance <= 1e-8 * m2)
		{
			return CalculateCenteredMoments(n, s, normalization);
		}

		var third = m3 - 3.0 * m1 * m2 + 2.0 * meanSquared * m1;
		var fourth = m4 - 4.0 * m1 * m3 + 6.0 * meanSquared * m2 - 3.0 * meanSquared * meanSquared;

		return new UnivariateMoments<double>(
			m1,
			variance,
			third / variance / Math.Sqrt(variance),
			fourth / variance / variance - 3.0);
	}

	private static UnivariateMoments<double> CalculateCenteredMoments(long n, double s, double normalization)
	{
		// Shift the origin to the most probable value:
		// Y = X - 1.
		var first = new CompensatedSum<double>();

		for (var k = 2L; k <= n; k++)
		{
			var weight = Math.Exp(-s * Math.Log(k)) / normalization;

			first.Add((k - 1.0) * weight);
		}

		var mean = first.Value;

		var second = new CompensatedSum<double>();
		var third = new CompensatedSum<double>();
		var fourth = new CompensatedSum<double>();

		for (var k = 1L; k <= n; k++)
		{
			var weight = Math.Exp(-s * Math.Log(k)) / normalization;
			var delta = k - 1.0 - mean;
			var square = delta * delta;

			second.Add(weight * square);
			third.Add(weight * square * delta);
			fourth.Add(weight * square * square);
		}

		var variance = second.Value;

		if (variance == 0.0)
		{
			return new UnivariateMoments<double>(1.0 + mean, 0.0, double.NaN, double.NaN);
		}

		return new UnivariateMoments<double>(
			1.0 + mean,
			variance,
			third.Value / variance / Math.Sqrt(variance),
			fourth.Value / variance / variance - 3.0);
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static double RawMoment(int order, long n, double s, double normalization)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0 || n == 1)
			return 1.0;

		var logMoment = GeneralizedHarmonicNumber.LogSumRange(1, n, s - order) - Math.Log(normalization);

		return Math.Exp(logMoment);
	}

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public static double ProbabilityGeneratingFunction(double z, long n, double s, double normalization)
	{
		MathArgumentException.ThrowIfNotProbability(z);

		if (z == 0.0)
			return 0.0;

		if (z == 1.0)
			return 1.0;

		var logZ = Math.Log(z);
		var sum = new CompensatedSum<double>();

		for (var k = 1L; k <= n; k++)
		{
			var term = Math.Exp(k * logZ - s * Math.Log(k));

			sum.Add(term);

			var remainingBound = term * z / (1.0 - z);

			if (remainingBound <= sum.Value * 1e-15)
				break;
		}

		return Math.Clamp(sum.Value / normalization, 0.0, 1.0);
	}

	/// <summary>Calculates the entropy.</summary>
	[Pure]
	public static double Entropy(long n, double s, double normalization)
	{
		if (n == 1)
			return 0.0;

		var sum = new CompensatedSum<double>();

		for (var k = 2L; k <= n; k++)
		{
			var logK = Math.Log(k);
			var term = Math.Exp(-s * logK) * logK;

			sum.Add(term);
		}

		return Math.Log(normalization) + s * (sum.Value / normalization);
	}
}
