using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the Gauss–Kuzmin distribution.
/// </summary>
public static class GaussKuzminFunctions
{
	#region Characteristics

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>() where T : IFloatingPointIeee754<T>
		=> Constants<T>.Moments;

	/// <summary>Gets the median of the distribution.</summary>
	[Pure]
	public static TInteger Median<TInteger>() where TInteger : IBinaryInteger<TInteger>
		=> Numbers<TInteger>.Two;

	/// <summary>Gets the mode of the distribution.</summary>
	[Pure]
	public static TInteger Mode<TInteger>() where TInteger : IBinaryInteger<TInteger>
		=> TInteger.One;

	#endregion

	#region Probability Mass

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(T k)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(k))
			return T.NaN;

		if (!IsSupported(k))
			return T.Zero;

		var inverse = (T.One / k) / (k + Numbers<T>.Two);

		return T.LogP1(inverse) / Logs<T>.NaturalTwo;
	}

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(T k)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(k))
			return T.NaN;

		if (!IsSupported(k))
			return T.NegativeInfinity;

		var logInverse = -T.Log(k) - T.Log(k + Numbers<T>.Two);

		return LogMath.LogLogP1Exp(logInverse) - Constants<T>.LogNaturalTwo;
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T k) where T : IFloatingPointIeee754<T>
		=> -T.ExpM1(LogSurvivalFunction(k));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T k) where T : IFloatingPointIeee754<T>
		=> LogMath.LogOneMinusExp(LogSurvivalFunction(k));

	#endregion

	#region Survival Function

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public static T SurvivalFunction<T>(T k) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.One)
			return T.One;

		if (T.IsPositiveInfinity(k))
			return T.Zero;

		var inverse = T.One / (T.Floor(k) + T.One);

		return T.LogP1(inverse) / Logs<T>.NaturalTwo;
	}

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T k) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.One)
			return T.Zero;

		if (T.IsPositiveInfinity(k))
			return T.NegativeInfinity;

		var logInverse = -T.Log(T.Floor(k) + T.One);

		return LogMath.LogLogP1Exp(logInverse) - Constants<T>.LogNaturalTwo;
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static TInteger Quantile<TInteger, TReal>(TReal p)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathArgumentException.ThrowIfNotProbability(p);
		return QuantileFromSurvival<TInteger, TReal>(TReal.One - p);
	}

	/// <summary>
	/// Calculates the quantile from a survival probability.
	/// </summary>
	[Pure]
	public static TInteger QuantileFromSurvival<TInteger, TReal>(TReal probability)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathArgumentException.ThrowIfNotProbability(probability);

		if (TReal.IsZero(probability))
			throw new OverflowException("The quantile is infinite.");

		if (probability == TReal.One)
			return TInteger.One;

		var denominator = TReal.ExpM1(probability * Logs<TReal>.NaturalTwo);
		var estimate = TReal.Max(TReal.One, TReal.Ceiling(TReal.One / denominator - TReal.One));
		var maximum = Floats<TReal>.MaxSafeInteger;

		if (!TReal.IsFinite(estimate) || estimate > maximum)
			throw new OverflowException("The quantile exceeds the numerical range.");

		var logProbability = TReal.Log(probability);

		bool Predicate(BigInteger k) => LogSurvivalFunction(TReal.CreateChecked(k)) <= logProbability;

		var candidate = BigInteger.CreateChecked(estimate);

		if (Predicate(candidate))
		{
			if (candidate == BigInteger.One || !Predicate(candidate - BigInteger.One))
				return TInteger.CreateChecked(candidate);
			
			return TInteger.CreateChecked(Bisection.LowerBound(Predicate, BigInteger.One, candidate));
		}

		var upper = BigInteger.CreateChecked(maximum);

		if (!Predicate(upper))
			throw new OverflowException("The quantile exceeds the numerical range.");

		return TInteger.CreateChecked(Bisection.LowerBound(Predicate, candidate + BigInteger.One, upper));
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public static T HazardFunction<T>(T k) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(k));

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T k)
		where T : IFloatingPointIeee754<T>
	{
		if (!IsSupported(k))
			return T.NaN;

		var logK = T.Log(k);
		var logMassFactor = LogMath.LogLogP1Exp(-logK - T.Log(k + Numbers<T>.Two));
		var logSurvivalFactor = LogMath.LogLogP1Exp(-logK);

		return T.Min(T.Zero, logMassFactor - logSurvivalFactor);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T k) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(k);

	/// <summary>
	/// Calculates the logarithmic cumulative hazard function.
	/// </summary>
	[Pure]
	public static T LogCumulativeHazardFunction<T>(T k) where T : IFloatingPointIeee754<T>
		=> T.Log(CumulativeHazardFunction(k));

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order == 0 ? T.One : T.PositiveInfinity;
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order == 0 ? T.Zero : T.PositiveInfinity;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order == 0 ? T.One : T.NaN;
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(order);
		return order == 0 ? T.One : T.NaN;
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> RawMoment<T>(order);

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> LogRawMoment<T>(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);
		return order == 1 ? T.PositiveInfinity : T.NaN;
	}

	#endregion

	#region Numerical Functions

	/// <summary>
	/// Determines whether the argument is a finite positive integer.
	/// </summary>
	[Pure]
	private static bool IsSupported<T>(T k) where T : IFloatingPointIeee754<T>
		=> T.IsFinite(k) && k >= T.One && T.IsInteger(k);

	#endregion

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly T LogNaturalTwo =
			T.Log(Logs<T>.NaturalTwo);

		public static readonly UnivariateMoments<T> Moments =
			new(
				Mean: T.PositiveInfinity,
				Variance: T.NaN,
				Skewness: T.NaN,
				ExcessKurtosis: T.NaN);
	}
}