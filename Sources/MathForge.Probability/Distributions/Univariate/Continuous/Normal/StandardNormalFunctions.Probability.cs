using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Error;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public static partial class StandardNormalFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(-Fractions<T>.Half * x, x, -Maths<T>.LnSqrtTau);

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
		=> Fractions<T>.Half * ComplementaryErrorFunction.Calculate(-x / Roots<T>.SquareTwo);

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
		=> LogSurvivalFunction(-x);

	/// <summary>
	/// Calculates the probability of the specified interval.
	/// </summary>
	[Pure]
	public static T IntervalProbability<T>(T lower, T upper) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogIntervalProbability(lower, upper));

	/// <summary>
	/// Calculates the logarithmic probability of the specified interval.
	/// </summary>
	[Pure]
	public static T LogIntervalProbability<T>(T lower, T upper) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(lower) || T.IsNaN(upper))
			return T.NaN;

		if (NumericUtils.GreaterThanOrEqual(lower, upper))
			return T.NegativeInfinity;

		if (T.IsNegativeInfinity(lower))
			return LogCumulativeDistribution(upper);

		if (T.IsPositiveInfinity(upper))
			return LogSurvivalFunction(lower);

		var width = upper - lower;
		var halfWidth = width * Fractions<T>.Half;
		var middle = lower + halfWidth;

		var threshold = Constants<T>.NarrowIntervalThreshold;

		if (!T.IsFinite(width) || NumericUtils.GreaterThanOrEqual(width, threshold) || NumericUtils.GreaterThanOrEqual(T.Abs(middle) * width, threshold))
			return NumericUtils.GreaterThanOrEqual(lower, T.Zero)
				? LogMath.LogSubtractExp(LogSurvivalFunction(lower), LogSurvivalFunction(upper))
				: LogMath.LogSubtractExp(LogCumulativeDistribution(upper), LogCumulativeDistribution(lower));

		var scaledMiddle = middle * halfWidth;
		var correction = T.FusedMultiplyAdd(scaledMiddle, scaledMiddle, -halfWidth * halfWidth) / Numbers<T>.Six;

		return T.Min(T.Zero, LogProbabilityDensity(middle) + T.Log(width) + T.LogP1(correction));

	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the standard normal quantile.</summary>
	[Pure]
	public static T Quantile<T>(T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return T.Zero;

		var x = ApproximateQuantile(p);

		return RefineQuantile(x, p);
	}

	private static T ApproximateQuantile<T>(T p) where T : IFloatingPointIeee754<T>
	{
		var half = Fractions<T>.Half;
		var two = Numbers<T>.Two;

		if (NumericUtils.LessThan(p, Constants<T>.LowerThreshold))
		{
			var q = T.Sqrt(-two * T.Log(p));

			return EvaluatePolynomial(Constants<T>.C, q)
				   / EvaluateTailPolynomial(Constants<T>.D, q);
		}

		if (NumericUtils.GreaterThan(p, Constants<T>.UpperThreshold))
		{
			var q = T.Sqrt(-two * T.LogP1(-p));

			return -EvaluatePolynomial(Constants<T>.C, q)
				   / EvaluateTailPolynomial(Constants<T>.D, q);
		}

		var centered = p - half;
		var squared = centered * centered;

		return centered
			   * EvaluatePolynomial(Constants<T>.A, squared)
			   / EvaluateTailPolynomial(Constants<T>.B, squared);
	}

	private static T RefineQuantile<T>(T x, T p) where T : IFloatingPointIeee754<T>
	{
		var lowerTail = NumericUtils.LessThanOrEqual(p, Fractions<T>.Half);

		var logTarget = lowerTail
			? T.Log(p)
			: T.LogP1(-p);

		var logTail = lowerTail
			? LogCumulativeDistribution(x)
			: LogSurvivalFunction(x);

		var logDensity = LogProbabilityDensity(x);
		var difference = logTail - logTarget;
		var correction = LogMath.Scale(T.ExpM1(difference), logTarget - logDensity);

		if (!lowerTail)
			correction = -correction;

		if (!T.IsFinite(correction))
			return x;

		var denominator = T.FusedMultiplyAdd(
			Fractions<T>.Half * x,
			correction,
			T.One);

		if (T.IsZero(denominator) || !T.IsFinite(denominator))
			return x;

		var refined = x - correction / denominator;

		return T.IsFinite(refined) ? refined : x;
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> Fractions<T>.Half * ComplementaryErrorFunction.Calculate(x / Roots<T>.SquareTwo);

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T x)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsNegativeInfinity(x))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (T.IsNegative(x) && !T.IsZero(x))
			return LogMath.LogOneMinusExp(LogSurvivalFunction(-x));

		if (T.IsZero(x))
			return Logs<T>.NegativeNaturalTwo;

		if (NumericUtils.GreaterThanOrEqual(x, Constants<T>.AsymptoticThreshold))
			return LogProbabilityDensity(x) + LogMillsRatio(x);

		var survival = SurvivalFunction(x);

		if (NumericUtils.GreaterThan(survival, T.Zero))
			return T.Log(survival);

		return LogProbabilityDensity(x) + LogMillsRatio(x);
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public static T HazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T x)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsNegativeInfinity(x))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.PositiveInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, Constants<T>.AsymptoticThreshold))
			return -LogMillsRatio(x);

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the cumulative hazard.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(x);

	#endregion
}
