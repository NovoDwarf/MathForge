using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Normal;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the truncated standard normal distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed class StandardTruncatedNormalFunctions<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private readonly T _logLowerDensity;
	private readonly T _logUpperDensity;
	private readonly T _logStandardDeviation;

	/// <summary>
	/// Initializes the truncated standard normal distribution functions.
	/// </summary>
	/// <param name="minimum">The lower truncation boundary.</param>
	/// <param name="maximum">The upper truncation boundary.</param>
	public StandardTruncatedNormalFunctions(T minimum, T maximum)
	{
		MathArgumentException.ThrowIfIsNaN(minimum);
		MathArgumentException.ThrowIfIsNaN(maximum);
		MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

		Minimum = minimum;
		Maximum = maximum;

		LogNormalization =
			StandardNormalFunctions.LogIntervalProbability(minimum, maximum);

		if (!T.IsFinite(LogNormalization))
			throw new ArithmeticException("Unable to evaluate truncation probability.");

		_logLowerDensity = T.IsFinite(minimum) ? StandardNormalFunctions.LogProbabilityDensity(minimum) - LogNormalization : T.NegativeInfinity;
		_logUpperDensity = T.IsFinite(maximum) ? StandardNormalFunctions.LogProbabilityDensity(maximum) - LogNormalization : T.NegativeInfinity;

		Moments = CalculateMoments();

		StandardDeviation = T.Sqrt(Moments.Variance);
		_logStandardDeviation = T.Log(StandardDeviation);
	}

	#region Properties

	/// <summary>Gets the lower truncation boundary.</summary>
	public T Minimum { get; }

	/// <summary>Gets the upper truncation boundary.</summary>
	public T Maximum { get; }

	/// <summary>Gets the logarithmic normalization factor.</summary>
	public T LogNormalization { get; }

	/// <summary>Gets the normalization factor.</summary>
	public T Normalization => T.Exp(LogNormalization);

	/// <summary>Indicates whether the lower boundary is finite.</summary>
	public bool IsLowerBounded => T.IsFinite(Minimum);

	/// <summary>Indicates whether the upper boundary is finite.</summary>
	public bool IsUpperBounded => T.IsFinite(Maximum);

	/// <summary>Indicates whether both boundaries are finite.</summary>
	public bool IsBounded => IsLowerBounded && IsUpperBounded;

	/// <summary>Indicates whether the distribution is untruncated.</summary>
	public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => Minimum == -Maximum;

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public T Median => IsSymmetric ? T.Zero : Quantile(Fractions<T>.Half);

	/// <summary>Gets the mode.</summary>
	public T Mode => T.Clamp(T.Zero, Minimum, Maximum);

	/// <summary>Gets the variance.</summary>
	public T Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>Gets the skewness.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>Gets the differential entropy.</summary>
	public T DifferentialEntropy => IsUntruncated
		? NormalConstants<T>.DifferentialEntropy
		: T.FusedMultiplyAdd(Fractions<T>.Half, RawMoment(2), LogNormalization + Maths<T>.LnSqrtTau);

	#endregion

	#region Probability Density

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < Minimum || x > Maximum || T.IsInfinity(x))
			return T.NegativeInfinity;

		if (x == Minimum)
			return _logLowerDensity;

		if (x == Maximum)
			return _logUpperDensity;

		return StandardNormalFunctions.LogProbabilityDensity(x) - LogNormalization;
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.NegativeInfinity;

		if (x >= Maximum)
			return T.Zero;

		if (IsUntruncated)
			return StandardNormalFunctions.LogCumulativeDistribution(x);

		if (IsSymmetric && T.IsZero(x))
			return Logs<T>.NegativeNaturalTwo;

		var lower = EvaluateLogIntervalProbability(Minimum, x);

		if (lower <= Logs<T>.NegativeNaturalTwo)
			return lower;

		var upper = EvaluateLogIntervalProbability(x, Maximum);

		return LogMath.LogOneMinusExp(upper);
	}

	#endregion

	#region Survival Function

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.Zero;

		if (x >= Maximum)
			return T.NegativeInfinity;

		if (IsUntruncated)
			return StandardNormalFunctions.LogSurvivalFunction(x);

		if (IsSymmetric && T.IsZero(x))
			return Logs<T>.NegativeNaturalTwo;

		var upper = EvaluateLogIntervalProbability(x, Maximum);

		if (upper <= Logs<T>.NegativeNaturalTwo)
			return upper;

		var lower = EvaluateLogIntervalProbability(Minimum, x);

		return LogMath.LogOneMinusExp(lower);
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsSymmetric && p == Fractions<T>.Half)
			return T.Zero;

		if (IsUntruncated)
			return StandardNormalFunctions.Quantile(p);

		var upperTail = p > Fractions<T>.Half;

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Reached(T x)
		{
			return upperTail
				? LogSurvivalFunction(x) <= target
				: LogCumulativeDistribution(x) >= target;
		}

		var lower = IsLowerBounded
			? Minimum
			: T.Min(-T.One, Maximum - T.One);

		var upper = IsUpperBounded
			? Maximum
			: T.Max(T.One, Minimum + T.One);

		lower = T.Max(lower, T.MinValue);
		upper = T.Min(upper, T.MaxValue);

		while (!IsLowerBounded && Reached(lower))
		{
			var next = T.Max(T.MinValue, lower * Numbers<T>.Two);

			if (next == lower)
				return lower;

			lower = next;
		}

		while (!IsUpperBounded && !Reached(upper))
		{
			var next = T.Min(
				T.MaxValue,
				upper * Numbers<T>.Two);

			if (next == upper)
				return T.PositiveInfinity;

			upper = next;
		}

		return Bisection.LowerBoundRepresentable(Reached, lower, upper);
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || x > Maximum)
			return T.NaN;

		if (x < Minimum || T.IsNegativeInfinity(x))
			return T.NegativeInfinity;

		if (x == Maximum)
			return T.PositiveInfinity;

		if (!IsUpperBounded)
			return StandardNormalFunctions.LogHazardFunction(x);

		return StandardNormalFunctions.LogProbabilityDensity(x) - StandardNormalFunctions.LogIntervalProbability(x, Maximum);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return Mean;
			case 2: return T.FusedMultiplyAdd(Mean, Mean, Variance);
		}

		if (IsUntruncated)
			return StandardNormalFunctions.RawMoment<T>(order);

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return EvaluateMoment(order, T.Zero, T.One, Mean);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Variance;
		}

		if (IsUntruncated)
			return StandardNormalFunctions.CentralMoment<T>(order);

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return MomentMath.LogScaleCentralMoment(StandardizedMoment(order), _logStandardDeviation, order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (!(Variance > T.Zero))
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return Skewness;
			case 4: return Kurtosis;
		}

		if (IsUntruncated)
			return StandardNormalFunctions.StandardizedMoment<T>(order);

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return EvaluateMoment(order, Mean, StandardDeviation, T.Zero);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Variance;
		}

		if (IsUntruncated || IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return MomentMath.LogScaleCentralMoment(StandardizedCumulant(order), _logStandardDeviation, order);
	}

	/// <summary>Calculates a cumulant of the standardized distribution.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (!(Variance > T.Zero))
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return Skewness;
			case 4: return ExcessKurtosis;
		}

		if (IsUntruncated || IsSymmetric && (order & 1) != 0)
			return T.Zero;

		return MomentMath.CumulantFromCentralMoments(StandardizedMoment, order);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		if (IsUntruncated)
			return StandardNormalFunctions.LogMomentGeneratingFunction(t);

		if (T.IsPositiveInfinity(t))
			return Maximum > T.Zero ? T.PositiveInfinity : T.NegativeInfinity;
		
		if (T.IsNegativeInfinity(t))
			return Minimum < T.Zero ? T.PositiveInfinity : T.NegativeInfinity;
		
		var scaled = t * StandardDeviation;

		if (T.Abs(scaled) < Constants.GeneratingFunctionThreshold && T.IsFinite(Skewness) && T.IsFinite(ExcessKurtosis))
			return EvaluateCumulantExpansion(t, scaled);

		var logProbability = StandardNormalFunctions.LogIntervalProbability(Minimum - t, Maximum - t);

		return T.FusedMultiplyAdd(Fractions<T>.Half * t, t, logProbability) - LogNormalization;
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	#endregion

	#region Moment Calculations

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public UnivariateMoments<T> CalculateMoments()
	{
		if (IsUntruncated)
			return StandardNormalFunctions.CalculateMoments<T>();

		var mean = IsSymmetric
			? T.Zero
			: BoundaryDifference(0, T.Zero, T.One, T.Zero);
	
		mean = T.Clamp(mean, Minimum, Maximum);

		var variance = EvaluateMoment(2, mean, T.One, T.Zero);

		if (!(variance > T.Zero) || !T.IsFinite(variance))
			return new UnivariateMoments<T>(mean, T.NaN, T.NaN, T.NaN);
			
		var deviation = T.Sqrt(variance);
		var skewness = IsSymmetric
			? T.Zero
			: EvaluateMoment(3, mean, deviation, T.Zero);
	
		var kurtosis = EvaluateMoment(4, mean, deviation, T.Zero);

		return new UnivariateMoments<T>(mean, variance, skewness, kurtosis - Numbers<T>.Three);
	}

	/// <summary>
	/// Evaluates a moment of an affine transformation
	/// using the truncated normal moment recurrence.
	/// </summary>
	private T EvaluateMoment(int order, T center, T scale, T firstMoment)
	{
		switch (order)
		{
			case 0: return T.One;
			case 1: return firstMoment;
		}

		var previous = T.One;
		var current = firstMoment;

		var inverseScale = T.One / scale;
		var inverseVariance = inverseScale * inverseScale;
		var normalizedCenter = center / scale;
		var logScale = T.Log(scale);

		for (long r = 2; r <= order; r++)
		{
			var boundary = BoundaryDifference((int)(r - 1), center, scale, logScale);
			var coefficient = T.CreateChecked(r - 1) * inverseVariance;
			var next = T.FusedMultiplyAdd(coefficient, previous, T.FusedMultiplyAdd(-normalizedCenter, current, boundary));

			previous = current;
			current = next;
		}

		return current;
	}

	#endregion

	#region Boundary Calculations

	/// <summary>
	/// Calculates the difference between the lower and upper
	/// boundary contributions to a moment.
	/// </summary>
	private T BoundaryDifference(int power, T center, T scale, T logScale)
	{
		var lower = BoundaryTerm(Minimum, _logLowerDensity, power, center, scale, logScale);
		var upper = BoundaryTerm(Maximum, _logUpperDensity, power, center, scale, logScale);

		return (lower - upper).ToValue();
	}

	/// <summary>
	/// Calculates a boundary contribution in signed
	/// logarithmic representation.
	/// </summary>
	private static SignedLog<T> BoundaryTerm(T x, T logDensity, int power, T center, T scale, T logScale)
	{
		if (T.IsInfinity(x))
			return SignedLog<T>.Zero;

		var logMagnitude = logDensity - logScale;

		if (power == 0)
			return new SignedLog<T>(T.One, logMagnitude);

		var value = (x - center) / scale;

		if (T.IsZero(value))
			return SignedLog<T>.Zero;

		logMagnitude = T.FusedMultiplyAdd(T.CreateChecked(power), T.Log(T.Abs(value)), logMagnitude);

		var sign = value < T.Zero && (power & 1) != 0
			? -T.One
			: T.One;

		return new SignedLog<T>(sign, logMagnitude);
	}

	#endregion

	#region Numerical Functions

	/// <summary>
	/// Calculates the logarithmic probability of a subinterval
	/// relative to the truncation interval.
	/// </summary>
	private T EvaluateLogIntervalProbability(T lower, T upper) 
		=> T.Min(T.Zero, StandardNormalFunctions.LogIntervalProbability(lower, upper) - LogNormalization);

	/// <summary>
	/// Evaluates the fourth-order cumulant expansion
	/// of the logarithmic moment generating function.
	/// </summary>
	private T EvaluateCumulantExpansion(T t, T scaled)
	{
		var coefficient = T.FusedMultiplyAdd(ExcessKurtosis / Constants.TwentyFour, scaled, Skewness / Numbers<T>.Six);

		coefficient = T.FusedMultiplyAdd(coefficient, scaled, Fractions<T>.Half);

		return T.FusedMultiplyAdd(scaled * scaled, coefficient, t * Mean);
	}

	#endregion

	private static class Constants
	{
		public static readonly T TwentyFour = Numbers<T>.Four * Numbers<T>.Six;

		public static readonly T GeneratingFunctionThreshold = T.CreateChecked(1e-4);
	}
}