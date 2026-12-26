using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.IdealSoliton;

/// <summary>Evaluates probability functions for the ideal soliton degree distribution.</summary>
public static class IdealSolitonFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	internal static void ValidateK(long k)
	{
		MathGuard.ThrowIfNegativeOrZero(k);
		MathGuard.ThrowIfGreaterThan(k, long.CreateSaturating(Floats<TReal>.MaxSafeInteger));
	}

	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static TReal ProbabilityMass(long x, long k)
	{
		ValidateK(k);

		if (x < 1 || x > k)
			return TReal.Zero;

		if (x == 1)
			return TReal.One / TReal.CreateChecked(k);

		return (TReal.One / TReal.CreateChecked(x)) / TReal.CreateChecked(x - 1);
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static TReal LogProbabilityMass(long x, long k)
	{
		ValidateK(k);

		if (x < 1 || x > k)
			return TReal.NegativeInfinity;

		if (x == 1)
			return -TReal.Log(TReal.CreateChecked(k));

		return -TReal.Log(TReal.CreateChecked(x)) - TReal.Log(TReal.CreateChecked(x - 1));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static TReal CumulativeDistribution(long x, long k)
	{
		ValidateK(k);

		if (x < 1)
			return TReal.Zero;

		if (x >= k)
			return TReal.One;

		if (x == 1)
			return TReal.One / TReal.CreateChecked(k);

		return TReal.One - SurvivalFunction(x, k);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static TReal LogCumulativeDistribution(long x, long k)
	{
		ValidateK(k);

		if (x < 1)
			return TReal.NegativeInfinity;

		if (x >= k)
			return TReal.Zero;

		if (x == 1)
			return -TReal.Log(TReal.CreateChecked(k));

		return TReal.LogP1(-SurvivalFunction(x, k));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static long Quantile(TReal p, long k)
	{
		ValidateK(k);
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, TReal.Zero) || k == 1)
			return 1;

		if (NumericUtils.AreEqual(p, TReal.One))
			return k;

		if (NumericUtils.LessThanOrEqual(p, TReal.One / TReal.CreateChecked(k)))
			return 1;

		var survival = TReal.One - p;
		var estimate = TReal.Ceiling(TReal.One / (survival + TReal.One / TReal.CreateChecked(k)));
		var result = Math.Clamp(long.CreateSaturating(estimate), 1L, k);

		// Correct rounding near discrete boundaries.
		bool Reached(long x)
		{
			return NumericUtils.LessThanOrEqual(p, Fractions<TReal>.Half)
				? NumericUtils.GreaterThanOrEqual(CumulativeDistribution(x, k), p)
				: NumericUtils.LessThanOrEqual(SurvivalFunction(x, k), survival);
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
	public static TReal SurvivalFunction(long x, long k)
	{
		ValidateK(k);

		if (x < 1)
			return TReal.One;

		if (x >= k)
			return TReal.Zero;

		return (TReal.CreateChecked(k - x) / TReal.CreateChecked(k)) / TReal.CreateChecked(x);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static TReal LogSurvivalFunction(long x, long k)
	{
		ValidateK(k);

		if (x < 1)
			return TReal.Zero;

		if (x >= k)
			return TReal.NegativeInfinity;

		return TReal.Log(TReal.CreateChecked(k - x)) - TReal.Log(TReal.CreateChecked(k)) - TReal.Log(TReal.CreateChecked(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static TReal HazardFunction(long x, long k)
	{
		ValidateK(k);

		if (x < 1 || x > k)
			return TReal.NaN;

		if (x == 1)
			return TReal.One / TReal.CreateChecked(k);

		if (x == k)
			return TReal.One;

		return (TReal.CreateChecked(k) / TReal.CreateChecked(x)) / TReal.CreateChecked(k - x + 1);
	}

	#endregion

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	public static UnivariateMoments<TReal> CalculateMoments(long k)
	{
		ValidateK(k);

		switch (k)
		{
			case 1: return UnivariateMoments<TReal>.MeanOne;
			case 2: return new UnivariateMoments<TReal>(Fractions<TReal>.ThreeHalves, Fractions<TReal>.Quarter, TReal.Zero, -Numbers<TReal>.Two);
		}

		var m1 = RawMoment(1, k);
		var m2 = RawMoment(2, k);
		var m3 = RawMoment(3, k);
		var m4 = RawMoment(4, k);

		var meanSquared = m1 * m1;

		var variance = TReal.FusedMultiplyAdd(
			-m1, m1, m2);

		var thirdCentralMoment =
			m3
			- Numbers<TReal>.Three * m1 * m2
			+ Numbers<TReal>.Two * meanSquared * m1;

		var fourthCentralMoment =
			m4
			- Numbers<TReal>.Four * m1 * m3
			+ Numbers<TReal>.Six * meanSquared * m2
			- Numbers<TReal>.Three * meanSquared * meanSquared;

		var skewness =
			thirdCentralMoment
			/ variance
			/ TReal.Sqrt(variance);

		var excessKurtosis =
			fourthCentralMoment
			/ variance
			/ variance
			- Numbers<TReal>.Three;

		return new UnivariateMoments<TReal>(
			Mean: m1,
			Variance: variance,
			Skewness: skewness,
			ExcessKurtosis: excessKurtosis);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public static TReal RawMoment(int order, long k)
	{
		ValidateK(k);
		MathGuard.ThrowIfNegative(order);

		if (order == 0 || k == 1)
			return TReal.One;

		var n = TReal.CreateChecked(k);
		var mean = HarmonicNumber<TReal>.Calculate(k);

		return order switch
		{
			1 => mean,
			2 => mean + n - TReal.One,
			3 => mean + (n - TReal.One) * (n + Numbers<TReal>.Four) / Numbers<TReal>.Two,
			4 => mean + (n - TReal.One) * (Numbers<TReal>.Two * n * n + Numbers<TReal>.Five * n + TReal.CreateChecked(18)) / Numbers<TReal>.Six,
			_ => CalculateRawMoment(order, k)
		};
	}

	private static TReal CalculateRawMoment(int order, long k)
	{
		var sum = new CompensatedSum<TReal>();

		sum.Add(TReal.One / TReal.CreateChecked(k));

		for (var x = 2L; x <= k; x++)
		{
			var logTerm = (TReal.CreateChecked(order) - TReal.One) * TReal.Log(TReal.CreateChecked(x)) - TReal.Log(TReal.CreateChecked(x - 1));
			var term = TReal.Exp(logTerm);

			if (TReal.IsPositiveInfinity(term))
				return TReal.PositiveInfinity;

			sum.Add(term);
		}

		return sum.Value;
	}

	#endregion
}
