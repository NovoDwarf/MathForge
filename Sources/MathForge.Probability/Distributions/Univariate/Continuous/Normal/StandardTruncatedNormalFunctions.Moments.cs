using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class StandardTruncatedNormalFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	#region Moments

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

		if (!(NumericUtils.GreaterThan(variance, T.Zero)) || !T.IsFinite(variance))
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

		var sign = NumericUtils.LessThan(value, T.Zero) && (power & 1) != 0
			? -T.One
			: T.One;

		return new SignedLog<T>(sign, logMagnitude);
	}

	#endregion

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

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

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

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

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (!(NumericUtils.GreaterThan(Variance, T.Zero)))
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

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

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
		MathGuard.ThrowIfNegativeOrZero(order);

		if (!(NumericUtils.GreaterThan(Variance, T.Zero)))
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
			return NumericUtils.GreaterThan(Maximum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		if (T.IsNegativeInfinity(t))
			return NumericUtils.LessThan(Minimum, T.Zero) ? T.PositiveInfinity : T.NegativeInfinity;

		var scaled = t * StandardDeviation;

		if (NumericUtils.LessThan(T.Abs(scaled), Constants.GeneratingFunctionThreshold) && T.IsFinite(Skewness) && T.IsFinite(ExcessKurtosis))
			return EvaluateCumulantExpansion(t, scaled);

		var logProbability = StandardNormalFunctions.LogIntervalProbability(Minimum - t, Maximum - t);

		return T.FusedMultiplyAdd(Fractions<T>.Half * t, t, logProbability) - LogNormalization;
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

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
}
