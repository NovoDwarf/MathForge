using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Combinatorics;
using MathForge.Numerical.Functions.Special.Error;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Normal;

/// <summary>
/// Provides probability and moment functions for the
/// standard normal distribution.
/// </summary>
public static class StandardNormalFunctions
{
	#region Probability Density

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T> 
		=> T.FusedMultiplyAdd(-Fractions<T>.Half * x, x, -Maths<T>.LnSqrtTau);

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
		=> Fractions<T>.Half * ComplementaryErrorFunction.Calculate(-x / Roots<T>.SquareTwo);

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
		=> LogSurvivalFunction(-x);

	#endregion

	#region Survival Function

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

		if (x >= Constants<T>.AsymptoticThreshold) 
			return LogProbabilityDensity(x) + LogMillsRatio(x);
		
		var survival = SurvivalFunction(x);

		if (survival > T.Zero)
			return T.Log(survival);

		return LogProbabilityDensity(x) + LogMillsRatio(x);
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the standard normal quantile.</summary>
	[Pure]
	public static T Quantile<T>(T p) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.NegativeInfinity;

		if (p == T.One)
			return T.PositiveInfinity;

		if (p == Fractions<T>.Half)
			return T.Zero;

		var x = ApproximateQuantile(p);

		return RefineQuantile(x, p);
	}

	private static T ApproximateQuantile<T>(T p) where T : IFloatingPointIeee754<T>
	{
		var half = Fractions<T>.Half;
		var two = Numbers<T>.Two;

		if (p < Constants<T>.LowerThreshold)
		{
			var q = T.Sqrt(-two * T.Log(p));

			return EvaluatePolynomial(Constants<T>.C, q)
			       / EvaluateTailPolynomial(Constants<T>.D, q);
		}

		if (p > Constants<T>.UpperThreshold)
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
		var lowerTail = p <= Fractions<T>.Half;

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

		if (x >= Constants<T>.AsymptoticThreshold)
			return -LogMillsRatio(x);

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the cumulative hazard.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(x);

	#endregion

	#region Interval Probability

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

		if (lower >= upper)
			return T.NegativeInfinity;

		if (T.IsNegativeInfinity(lower))
			return LogCumulativeDistribution(upper);

		if (T.IsPositiveInfinity(upper))
			return LogSurvivalFunction(lower);

		var width = upper - lower;
		var halfWidth = width * Fractions<T>.Half;
		var middle = lower + halfWidth;

		var threshold = Constants<T>.NarrowIntervalThreshold;

		if (!T.IsFinite(width) || width >= threshold || T.Abs(middle) * width >= threshold)
			return lower >= T.Zero
				? LogMath.LogSubtractExp(LogSurvivalFunction(lower), LogSurvivalFunction(upper))
				: LogMath.LogSubtractExp(LogCumulativeDistribution(upper), LogCumulativeDistribution(lower));
		
		var scaledMiddle = middle * halfWidth;
		var correction = T.FusedMultiplyAdd(scaledMiddle, scaledMiddle, -halfWidth * halfWidth) / Numbers<T>.Six;

		return T.Min(T.Zero, LogProbabilityDensity(middle) + T.Log(width) + T.LogP1(correction));

	}

	#endregion

	#region Moments

	/// <summary>Returns the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>() where T : IFloatingPointIeee754<T>
		=> Constants<T>.Moments;

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> CentralMoment<T>(order);

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> LogCentralMoment<T>(order);

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.Zero;

		return order switch
		{
			0 or 2 => T.One,
			4 => Numbers<T>.Three,
			6 => Numbers<T>.Fifteen,
			_ => T.Exp(LogCentralMoment<T>(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public static T LogCentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		return order switch
		{
			0 or 2 => T.Zero,
			4 => Logs<T>.NaturalThree,
			_ => LogDoubleFactorialFunction.Calculate<T>(order - 1)
		};
	}

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> CentralMoment<T>(order);

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public static T LogStandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> LogCentralMoment<T>(order);

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);
		return order == 2 ? T.One : T.Zero;
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> (Fractions<T>.Half * t) * t;

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(t);

	#endregion

	#region Numerical Functions

	/// <summary>
	/// Calculates the logarithm of the asymptotic Mills ratio.
	/// </summary>
	private static T LogMillsRatio<T>(T x) where T : IFloatingPointIeee754<T>
	{
		var inverse = T.One / x;
		var inverseSquared = inverse * inverse;

		var term = T.One;
		var correction = T.Zero;

		for (var n = 1; n <= 100; n++)
		{
			var coefficient = T.CreateChecked(2 * n - 1);

			var next = -term * coefficient * inverseSquared;

			if (T.Abs(next) >= T.Abs(term))
				break;

			correction += next;
			term = next;

			if (T.Abs(term) <= Floats<T>.MachineEpsilon)
				break;
		}

		return T.LogP1(correction) - T.Log(x);
	}

	private static T EvaluatePolynomial<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
	{
		var result = coefficients[0];

		for (var i = 1; i < coefficients.Length; i++)
			result = T.FusedMultiplyAdd(result, x, coefficients[i]);

		return result;
	}

	private static T EvaluateTailPolynomial<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(EvaluatePolynomial(coefficients, x), x, T.One);

	#endregion

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly T LowerThreshold = T.CreateChecked(0.02425);

		public static readonly T UpperThreshold = T.One - LowerThreshold;

		public static readonly T AsymptoticThreshold = Numbers<T>.Ten;

		public static readonly T NarrowIntervalThreshold = T.CreateChecked(1e-3);

		public static readonly UnivariateMoments<T> Moments = new(T.Zero, T.One, T.Zero, T.Zero);

		public static readonly T[] A =
		[
			T.CreateChecked(-3.969683028665376e+01),
			T.CreateChecked(2.209460984245205e+02),
			T.CreateChecked(-2.759285104469687e+02),
			T.CreateChecked(1.383577518672690e+02),
			T.CreateChecked(-3.066479806614716e+01),
			T.CreateChecked(2.506628277459239e+00)
		];

		public static readonly T[] B =
		[
			T.CreateChecked(-5.447609879822406e+01),
			T.CreateChecked(1.615858368580409e+02),
			T.CreateChecked(-1.556989798598866e+02),
			T.CreateChecked(6.680131188771972e+01),
			T.CreateChecked(-1.328068155288572e+01)
		];

		public static readonly T[] C =
		[
			T.CreateChecked(-7.784894002430293e-03),
			T.CreateChecked(-3.223964580411365e-01),
			T.CreateChecked(-2.400758277161838e+00),
			T.CreateChecked(-2.549732539343734e+00),
			T.CreateChecked(4.374664141464968e+00),
			T.CreateChecked(2.938163982698783e+00)
		];

		public static readonly T[] D =
		[
			T.CreateChecked(7.784695709041462e-03),
			T.CreateChecked(3.224671290700398e-01),
			T.CreateChecked(2.445134137142996e+00),
			T.CreateChecked(3.754408661907416e+00)
		];
	}
}