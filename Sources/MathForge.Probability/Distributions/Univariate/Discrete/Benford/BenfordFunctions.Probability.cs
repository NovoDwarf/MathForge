using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions
{
	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static double ProbabilityMass(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1 || digit >= radix)
			return 0.0;

		return double.LogP1(1.0 / digit) / Math.Log(radix);
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static double LogProbabilityMass(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1 || digit >= radix)
			return double.NegativeInfinity;

		return LogProbabilityMassCore(
			digit, Math.Log(Math.Log(radix)));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static double CumulativeDistribution(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return 0.0;

		if (digit >= radix - 1)
			return 1.0;

		return double.LogP1(digit) / Math.Log(radix);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static double LogCumulativeDistribution(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return double.NegativeInfinity;

		if (digit >= radix - 1)
			return 0.0;

		var logRadix = Math.Log(radix);
		var numerator = double.LogP1(digit);

		if (numerator <= 0.5 * logRadix)
			return Math.Log(numerator) - Math.Log(logRadix);

		return double.LogP1(-SurvivalFunctionCore(digit, radix, logRadix));
	}

	private static double LogProbabilityMassCore(int digit, double logLogRadix) 
		=> Math.Log(double.LogP1(1.0 / digit)) - logLogRadix;

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static int Quantile(double p, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotInRange(p, Interval.Normalized<double>());

		if (p == 0.0 || radix == 2)
			return 1;

		if (p == 1.0)
			return radix - 1;

		var logRadix = Math.Log(radix);
		var target = p * logRadix;

		var result = (int)Math.Clamp(Math.Ceiling(double.ExpM1(target)), 1.0, radix - 1.0);

		// Correct rounding near integer boundaries.

		while (result > 1 && Math.Log(result) / logRadix >= p)
			result--;
		
		while (result < radix - 1 && double.LogP1(result) / logRadix < p) 
			result++;
		
		return result;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static double SurvivalFunction(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return 1.0;

		if (digit >= radix - 1)
			return 0.0;

		return SurvivalFunctionCore(digit, radix, Math.Log(radix));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static double LogSurvivalFunction(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return 0.0;

		if (digit >= radix - 1)
			return double.NegativeInfinity;

		var logRadix = Math.Log(radix);
		var cumulative = double.LogP1(digit) / logRadix;

		if (cumulative <= 0.5)
			return double.LogP1(-cumulative);

		var relative = (radix - digit - 1.0) / (digit + 1.0);

		return Math.Log(double.LogP1(relative)) - Math.Log(logRadix);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static double HazardFunction(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return 0.0;

		if (digit >= radix)
			return double.NaN;

		if (digit == radix - 1)
			return 1.0;

		var numerator = double.LogP1(1.0 / digit);
		var denominator = double.LogP1((radix - (double)digit) / digit);

		return Math.Min(1.0, numerator / denominator);
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public static double LogHazardFunction(int digit, int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return double.NegativeInfinity;

		if (digit >= radix)
			return double.NaN;

		if (digit == radix - 1)
			return 0.0;

		var numerator = Math.Log(double.LogP1(1.0 / digit));
		var denominator = Math.Log(double.LogP1((radix - (double)digit) / digit));

		return Math.Min(0.0, numerator - denominator);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public static double CumulativeHazardFunction(int digit, int radix)
		=> -LogSurvivalFunction(digit, radix);

	private static double SurvivalFunctionCore(int digit, int radix, double logRadix)
	{
		var relative = (radix - digit - 1.0) / (digit + 1.0);
		return double.LogP1(relative) / logRadix;
	}

	#endregion
}
