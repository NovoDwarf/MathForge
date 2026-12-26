using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for a finite power law on ranks starting at one.</summary>
public static class ZipfFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static TReal LogProbabilityMass(long x, long n, TReal s, TReal logNormalization)
	{
		if (x < 1 || x > n)
			return TReal.NegativeInfinity;

		return -s * TReal.Log(TReal.CreateChecked(x)) - logNormalization;
	}

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static TReal ProbabilityMass(long x, long n, TReal s, TReal normalization)
		=> TReal.Exp(LogProbabilityMass(x, n, s, TReal.Log(normalization)));

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static TReal CumulativeDistribution(long x, long n, TReal s, TReal normalization)
	{
		if (x < 1)
			return TReal.Zero;

		if (x >= n)
			return TReal.One;

		var result = GeneralizedHarmonicNumber<TReal>.Calculate(x, s) / normalization;

		return TReal.Clamp(result, TReal.Zero, TReal.One);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static TReal LogCumulativeDistribution(long x, long n, TReal s, TReal normalization)
	{
		if (x < 1)
			return TReal.NegativeInfinity;

		if (x >= n)
			return TReal.Zero;

		var cdf = CumulativeDistribution(x, n, s, normalization);

		if (NumericUtils.LessThanOrEqual(cdf, Fractions<TReal>.Half))
			return TReal.Log(cdf);

		return TReal.LogP1(-SurvivalFunction(x, n, s, normalization));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static long Quantile(TReal p, long n, TReal s, TReal normalization)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, TReal.Zero) || n == 1)
			return 1;

		if (NumericUtils.AreEqual(p, TReal.One))
			return n;

		if (NumericUtils.LessThanOrEqual(p, TReal.One / normalization))
			return 1;

		var upperTail = NumericUtils.GreaterThan(p, Fractions<TReal>.Half);
		var target = upperTail ? TReal.LogP1(-p) : TReal.Log(p);

		var low = 1L;
		var high = n;

		while (low < high)
		{
			var middle = low + (high - low) / 2;

			var reached = upperTail
				? NumericUtils.LessThanOrEqual(LogSurvivalFunction(middle, n, s, normalization), target)
				: NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(middle, n, s, normalization), target);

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
	public static TReal SurvivalFunction(long x, long n, TReal s, TReal normalization)
		=> TReal.Exp(LogSurvivalFunction(x, n, s, normalization));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static TReal LogSurvivalFunction(long x, long n, TReal s, TReal normalization)
	{
		if (x < 1)
			return TReal.Zero;

		if (x >= n)
			return TReal.NegativeInfinity;

		var logTail = GeneralizedHarmonicNumber<TReal>.LogSumRange(x + 1, n, s);

		return TReal.Min(TReal.Zero, logTail - TReal.Log(normalization));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static TReal HazardFunction(long x, long n, TReal s)
	{
		if (x < 1 || x > n)
			return TReal.NaN;

		if (x == n)
			return TReal.One;

		var logMass = -s * TReal.Log(TReal.CreateChecked(x));
		var logTail = GeneralizedHarmonicNumber<TReal>.LogSumRange(x, n, s);

		return TReal.Exp(TReal.Min(TReal.Zero, logMass - logTail));
	}

	#endregion

	#region Moments

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<TReal> CalculateMoments(long n, TReal s, TReal normalization)
	{
		if (n == 1)
			return new UnivariateMoments<TReal>(TReal.One, TReal.Zero, TReal.NaN, TReal.NaN);

		var m1 = RawMoment(1, n, s, normalization);
		var m2 = RawMoment(2, n, s, normalization);
		var m3 = RawMoment(3, n, s, normalization);
		var m4 = RawMoment(4, n, s, normalization);

		var meanSquared = m1 * m1;

		var variance = TReal.FusedMultiplyAdd(
			-m1, m1, m2);

		// Raw moments can lose precision when
		// the distribution is concentrated at one.
		if (NumericUtils.LessThanOrEqual(variance, Floats<TReal>.SqrtMachineEpsilon * m2))
			return CalculateCenteredMoments(n, s, normalization);

		var third = m3 - Numbers<TReal>.Three * m1 * m2 + Numbers<TReal>.Two * meanSquared * m1;
		var fourth = m4 - Numbers<TReal>.Four * m1 * m3 + Numbers<TReal>.Six * meanSquared * m2 - Numbers<TReal>.Three * meanSquared * meanSquared;

		return new UnivariateMoments<TReal>(
			Mean: m1,
			Variance: variance,
			Skewness: third / variance / TReal.Sqrt(variance),
			ExcessKurtosis: fourth / variance / variance - Numbers<TReal>.Three);
	}

	private static UnivariateMoments<TReal> CalculateCenteredMoments(long n, TReal s, TReal normalization)
	{
		// Shift the origin to the most probable value:
		// Y = X - 1.
		var first = new CompensatedSum<TReal>();

		for (var k = 2L; k <= n; k++)
		{
			var weight = TReal.Exp(-s * TReal.Log(TReal.CreateChecked(k))) / normalization;
			first.Add((TReal.CreateChecked(k) - TReal.One) * weight);
		}

		var mean = first.Value;

		var second = new CompensatedSum<TReal>();
		var third = new CompensatedSum<TReal>();
		var fourth = new CompensatedSum<TReal>();

		for (var k = 1L; k <= n; k++)
		{
			var weight = TReal.Exp(-s * TReal.Log(TReal.CreateChecked(k))) / normalization;
			var delta = TReal.CreateChecked(k) - TReal.One - mean;
			var square = delta * delta;

			second.Add(weight * square);
			third.Add(weight * square * delta);
			fourth.Add(weight * square * square);
		}

		var variance = second.Value;

		if (NumericUtils.AreEqual(variance, TReal.Zero))
			return new UnivariateMoments<TReal>(TReal.One + mean, TReal.Zero, TReal.NaN, TReal.NaN);
		
		return new UnivariateMoments<TReal>(
			Mean: TReal.One + mean,
			Variance: variance,
			Skewness: third.Value / variance / TReal.Sqrt(variance),
			ExcessKurtosis: fourth.Value / variance / variance - Numbers<TReal>.Three);
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static TReal RawMoment(int order, long n, TReal s, TReal normalization)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0 || n == 1)
			return TReal.One;

		var logMoment = GeneralizedHarmonicNumber<TReal>.LogSumRange(1, n, s - TReal.CreateChecked(order)) - TReal.Log(normalization);

		return TReal.Exp(logMoment);
	}

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public static TReal ProbabilityGeneratingFunction(TReal z, long n, TReal s, TReal normalization)
	{
		MathGuard.ThrowIfNotProbability(z);

		if (NumericUtils.AreEqual(z, TReal.Zero))
			return TReal.Zero;

		if (NumericUtils.AreEqual(z, TReal.One))
			return TReal.One;

		var logZ = TReal.Log(z);
		var sum = new CompensatedSum<TReal>();

		for (var k = 1L; k <= n; k++)
		{
			var term = TReal.Exp(TReal.CreateChecked(k) * logZ - s * TReal.Log(TReal.CreateChecked(k)));

			sum.Add(term);

			var remainingBound = term * z / (TReal.One - z);

			if (NumericUtils.LessThanOrEqual(remainingBound, sum.Value * Numbers<TReal>.Four * Floats<TReal>.MachineEpsilon))
				break;
		}

		return TReal.Clamp(sum.Value / normalization, TReal.Zero, TReal.One);
	}

	/// <summary>Calculates the entropy.</summary>
	[Pure]
	public static TReal Entropy(long n, TReal s, TReal normalization)
	{
		if (n == 1)
			return TReal.Zero;

		var sum = new CompensatedSum<TReal>();

		for (var k = 2L; k <= n; k++)
		{
			var logK = TReal.Log(TReal.CreateChecked(k));
			var term = TReal.Exp(-s * logK) * logK;

			sum.Add(term);
		}

		return TReal.Log(normalization) + s * (sum.Value / normalization);
	}
}
