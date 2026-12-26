using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

public static partial class BenfordFunctions<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public static TReal MomentGeneratingFunction(int radix, TReal t)
		=> TReal.Exp(LogMomentGeneratingFunction(radix, t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public static TReal LogMomentGeneratingFunction(int radix, TReal t)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (TReal.IsNaN(t))
			return TReal.NaN;

		if (NumericUtils.AreEqual(t, TReal.Zero))
			return TReal.Zero;

		if (radix == 2 || TReal.IsInfinity(t))
			return t;

		var maximum = radix - 1;
		var logRadix = TReal.Log(TReal.CreateChecked(radix));

		// Close to zero, evaluate M(t) - 1 directly.
		if (NumericUtils.LessThanOrEqual(TReal.Abs(t), Fractions<TReal>.Eighth / TReal.CreateChecked(maximum)))
		{
			var sum = new CompensatedSum<TReal>();

			for (var k = 1; k < radix; k++)
			{
				var probability = TReal.LogP1(TReal.One / TReal.CreateChecked(k)) / logRadix;
				sum.Add(probability * TReal.ExpM1(t * TReal.CreateChecked(k)));
			}

			return TReal.LogP1(sum.Value);
		}

		// Extract the largest exponential factor:
		//
		// M(t) = exp(t * endpoint) * sum(p_k * exp(t * (k-endpoint))).

		var endpoint = NumericUtils.GreaterThan(t, TReal.Zero) ? maximum : 1;
		var logLogRadix = TReal.Log(logRadix);
		var logSum = TReal.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + t * (TReal.CreateChecked(k) - TReal.CreateChecked(endpoint));
			logSum = LogMath.LogAddExp(logSum, term);
		}

		return t * TReal.CreateChecked(endpoint) + logSum;
	}

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public static TReal ProbabilityGeneratingFunction(int radix, TReal z)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (TReal.IsNaN(z))
			return TReal.NaN;

		if (radix == 2)
			return z;

		if (NumericUtils.AreEqual(z, TReal.Zero))
			return TReal.Zero;

		if (NumericUtils.AreEqual(z, TReal.One))
			return TReal.One;

		if (TReal.IsPositiveInfinity(z))
			return TReal.PositiveInfinity;

		var maximum = radix - 1;

		if (TReal.IsNegativeInfinity(z))
			return (maximum & 1) == 0 ? TReal.PositiveInfinity : TReal.NegativeInfinity;

		if (NumericUtils.GreaterThan(z, TReal.Zero))
			return TReal.Exp(LogProbabilityGeneratingFunction(radix, z));

		// For negative arguments, separate positive
		// and negative terms in logarithmic space.

		var logAbsolute = TReal.Log(-z);
		var logLogRadix = TReal.Log(TReal.Log(TReal.CreateChecked(radix)));

		var endpoint = NumericUtils.GreaterThan(logAbsolute, TReal.Zero)
			? maximum
			: 1;

		var positive = TReal.NegativeInfinity;
		var negative = TReal.NegativeInfinity;

		for (var k = 1; k < radix; k++)
		{
			var term = LogProbabilityMassCore(k, logLogRadix) + (TReal.CreateChecked(k) - TReal.CreateChecked(endpoint)) * logAbsolute;

			if ((k & 1) == 0)
				positive = LogMath.LogAddExp(positive, term);
			else
				negative = LogMath.LogAddExp(negative, term);
		}

		var (sign, logMagnitude) = EvaluateLogSignedDifference(positive, negative);

		if (NumericUtils.AreEqual(sign, TReal.Zero))
			return TReal.Zero;

		return sign * TReal.Exp(logMagnitude + TReal.CreateChecked(endpoint) * logAbsolute);
	}

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public static TReal LogProbabilityGeneratingFunction(int radix, TReal z)
	{
		MathGuard.ThrowIfLessThan(radix, 2);

		if (TReal.IsNaN(z))
			return TReal.NaN;

		if (NumericUtils.AreEqual(z, TReal.Zero))
			return TReal.NegativeInfinity;

		if (NumericUtils.AreEqual(z, TReal.One))
			return TReal.Zero;

		if (NumericUtils.LessThan(z, TReal.Zero))
			return TReal.Log(ProbabilityGeneratingFunction(radix, z));

		var logarithm = NumericUtils.GreaterThanOrEqual(z, Fractions<TReal>.Half) && NumericUtils.LessThanOrEqual(z, Fractions<TReal>.ThreeHalves)
			? TReal.LogP1(z - TReal.One)
			: TReal.Log(z);

		return LogMomentGeneratingFunction(radix, logarithm);
	}
}
