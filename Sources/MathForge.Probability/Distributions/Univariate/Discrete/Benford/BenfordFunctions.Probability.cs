using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static TReal ProbabilityMass(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1 || digit >= radix)
			return TReal.Zero;

		return TReal.LogP1(TReal.One / TReal.CreateChecked(digit)) / TReal.Log(TReal.CreateChecked(radix));
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static TReal LogProbabilityMass(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1 || digit >= radix)
			return TReal.NegativeInfinity;

		return LogProbabilityMassCore(digit, TReal.Log(TReal.Log(TReal.CreateChecked(radix))));
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static TReal CumulativeDistribution(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.Zero;

		if (digit >= radix - 1)
			return TReal.One;

		return TReal.LogP1(TReal.CreateChecked(digit)) / TReal.Log(TReal.CreateChecked(radix));
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public static TReal LogCumulativeDistribution(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.NegativeInfinity;

		if (digit >= radix - 1)
			return TReal.Zero;

		var logRadix = TReal.Log(TReal.CreateChecked(radix));
		var numerator = TReal.LogP1(TReal.CreateChecked(digit));

		if (NumericUtils.LessThanOrEqual(numerator, Fractions<TReal>.Half * logRadix))
			return TReal.Log(numerator) - TReal.Log(logRadix);

		return TReal.LogP1(-SurvivalFunctionCore(digit, radix, logRadix));
	}

	private static TReal LogProbabilityMassCore(int digit, TReal logLogRadix)
		=> TReal.Log(TReal.LogP1(TReal.One / TReal.CreateChecked(digit))) - logLogRadix;

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public static int Quantile(TReal p, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, Interval.Normalized<TReal>());

		if (NumericUtils.AreEqual(p, TReal.Zero) || radix == 2)
			return 1;

		if (NumericUtils.AreEqual(p, TReal.One))
			return radix - 1;

		var logRadix = TReal.Log(TReal.CreateChecked(radix));
		var target = p * logRadix;

		var result = int.CreateChecked(TReal.Clamp(TReal.Ceiling(TReal.ExpM1(target)), TReal.One, TReal.CreateChecked(radix) - TReal.One));

		// Correct rounding near integer boundaries.

		while (result > 1 && NumericUtils.GreaterThanOrEqual(TReal.Log(TReal.CreateChecked(result)) / logRadix, p))
			result--;

		while (result < radix - 1 && NumericUtils.LessThan(TReal.LogP1(TReal.CreateChecked(result)) / logRadix, p))
			result++;

		return result;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public static TReal SurvivalFunction(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.One;

		if (digit >= radix - 1)
			return TReal.Zero;

		return SurvivalFunctionCore(digit, radix, TReal.Log(TReal.CreateChecked(radix)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public static TReal LogSurvivalFunction(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.Zero;

		if (digit >= radix - 1)
			return TReal.NegativeInfinity;

		var logRadix = TReal.Log(TReal.CreateChecked(radix));
		var cumulative = TReal.LogP1(TReal.CreateChecked(digit)) / logRadix;

		if (NumericUtils.LessThanOrEqual(cumulative, Fractions<TReal>.Half))
			return TReal.LogP1(-cumulative);

		var relative = (TReal.CreateChecked(radix - digit) - TReal.One) / (TReal.CreateChecked(digit) + TReal.One);

		return TReal.Log(TReal.LogP1(relative)) - TReal.Log(logRadix);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public static TReal HazardFunction(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.Zero;

		if (digit >= radix)
			return TReal.NaN;

		if (digit == radix - 1)
			return TReal.One;

		var numerator = TReal.LogP1(TReal.One / TReal.CreateChecked(digit));
		var denominator = TReal.LogP1((TReal.CreateChecked(radix) - TReal.CreateChecked(digit)) / TReal.CreateChecked(digit));

		return TReal.Min(TReal.One, numerator / denominator);
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public static TReal LogHazardFunction(int digit, int radix)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (digit < 1)
			return TReal.NegativeInfinity;

		if (digit >= radix)
			return TReal.NaN;

		if (digit == radix - 1)
			return TReal.Zero;

		var numerator = TReal.Log(TReal.LogP1(TReal.One / TReal.CreateChecked(digit)));
		var denominator = TReal.Log(TReal.LogP1((TReal.CreateChecked(radix) - TReal.CreateChecked(digit)) / TReal.CreateChecked(digit)));

		return TReal.Min(TReal.Zero, numerator - denominator);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public static TReal CumulativeHazardFunction(int digit, int radix)
		=> -LogSurvivalFunction(digit, radix);

	private static TReal SurvivalFunctionCore(int digit, int radix, TReal logRadix)
	{
		var relative = (TReal.CreateChecked(radix - digit) - TReal.One) / (TReal.CreateChecked(digit) + TReal.One);
		return TReal.LogP1(relative) / logRadix;
	}

	#endregion
}
