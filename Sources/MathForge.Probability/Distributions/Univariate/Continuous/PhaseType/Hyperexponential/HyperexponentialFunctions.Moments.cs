using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

public sealed partial class HyperexponentialFunctions<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private UnivariateMoments<T> CalculateNormalizedMoments()
	{
		if (IsExponential)
		{
			return new UnivariateMoments<T>(
				Mean: T.One,
				Variance: T.One,
				Skewness: Numbers<T>.Two, 
				ExcessKurtosis: Numbers<T>.Six);
		}

		var meanSum = new CompensatedSum<T>();

		for (var i = 0; i < ComponentCount; i++)
		{
			var weight = _probabilities[i];

			if (T.IsZero(weight))
				continue;

			var scale = MinimumRate / _rates[i];

			meanSum.Add(weight * scale);
		}

		var mean = meanSum.Value;

		var variance = new CompensatedSum<T>();
		var thirdMoment = new CompensatedSum<T>();
		var fourthMoment = new CompensatedSum<T>();

		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var six = Numbers<T>.Six;
		var eight = Numbers<T>.Eight;
		var nine = Numbers<T>.Nine;

		for (var i = 0; i < ComponentCount; i++)
		{
			var weight = _probabilities[i];

			if (T.IsZero(weight))
				continue;

			var scale = MinimumRate / _rates[i];
			var delta = scale - mean;

			var s2 = scale * scale;
			var s3 = s2 * scale;
			var s4 = s2 * s2;

			var d2 = delta * delta;
			var d3 = d2 * delta;
			var d4 = d2 * d2;

			var mu2 = s2 + d2;
			var mu3 = two * s3 + three * delta * s2 + d3;
			var mu4 = nine * s4 + eight * delta * s3 + six * d2 * s2 + d4;

			variance.Add(weight * mu2);
			thirdMoment.Add(weight * mu3);
			fourthMoment.Add(weight * mu4);
		}

		return MomentMath.FromCentralMoments(
			mean,
			variance.Value,
			thirdMoment.Value,
			fourthMoment.Value);
	}

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean,
			_ => T.Exp(LogRawMoment(order))
		};
	}

	/// <summary>Calculates the logarithm of a raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order == 1)
			return _logMean;

		var exponent = T.CreateChecked(order);
		var result = T.NegativeInfinity;

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var term = T.FusedMultiplyAdd(-exponent, _logRates[i], _logProbabilities[i]);

			result = LogMath.LogAddExp(result, term);
		}

		return LogGammaFunction.Calculate(exponent + T.One) + result;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Moments.Variance,
			3 => MomentMath.LogScaleCentralMoment(Moments.Skewness, _logStandardDeviation, order),
			4 => MomentMath.LogScaleCentralMoment(Moments.Kurtosis, _logStandardDeviation, order),
			_ => CalculateLogNormalizedCentralMoment(order).Scale(-T.CreateChecked(order) * _logMinimumRate).ToValue()
		};
	}

	private SignedLog<T> CalculateLogNormalizedCentralMoment(int order)
	{
		var positive = T.NegativeInfinity;
		var negative = T.NegativeInfinity;

		var logMean = T.Log(_normalizedMean);

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var logScale = LogMath.LogRatio(MinimumRate, _rates[i]);
			var moment = StandardExponentialFunctions.LogMomentAround(logScale, logMean, order);

			if (moment.IsNaN)
				return SignedLog<T>.NaN;

			if (moment.IsZero)
				continue;

			var term = _logProbabilities[i] + moment.LogMagnitude;

			if (NumericUtils.GreaterThan(moment.Sign, T.Zero))
				positive = LogMath.LogAddExp(positive, term);
			else
				negative = LogMath.LogAddExp(negative, term);
		}

		var result = new SignedLog<T>(T.One, positive) - new SignedLog<T>(T.One, negative);

		if ((order & 1) == 0 && NumericUtils.LessThan(result.Sign, T.Zero))
			return SignedLog<T>.NaN;

		return result;
	}

	#endregion

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
			3 => Moments.Skewness,
			4 => Moments.Kurtosis,
			_ => CalculateLogNormalizedCentralMoment(order).Scale(-T.CreateChecked(order) * T.Log(_normalizedStandardDeviation)).ToValue()
		};
	}

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Moments.Variance,
			3 => CentralMoment(3),
			4 => MomentMath.LogScaleCentralMoment(Moments.ExcessKurtosis, _logStandardDeviation, order),
			_ => CalculateHigherCumulant(order)
		};
	}

	private T CalculateHigherCumulant(int order)
	{
		if (IsExponential)
		{
			var exponent = T.CreateChecked(order);
			return T.Exp(LogGammaFunction.Calculate(exponent) - exponent * _logMinimumRate);
		}

		var cumulant = MomentMath.CumulantFromCentralMoments(StandardizedMoment, order);

		return MomentMath.LogScaleCentralMoment(cumulant, _logStandardDeviation, order);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>
	/// Calculates the logarithm of the moment generating function.
	/// </summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(t, MinimumRate))
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(t))
			return T.NegativeInfinity;

		if (IsExponential)
			return StandardExponentialFunctions.LogMomentGeneratingFunction(MinimumRate, t);
		
		if (NumericUtils.LessThanOrEqual(T.Abs(t), MinimumRate * Constants.MgfThreshold))
			return EvaluateLogMgfNearZero(t);

		var result = T.NegativeInfinity;

		for (var i = 0; i < ComponentCount; i++)
		{
			if (T.IsZero(_probabilities[i]))
				continue;

			var logMgf = StandardExponentialFunctions.LogMomentGeneratingFunction(_rates[i], t);

			result = LogMath.LogAddExp(result, _logProbabilities[i] + logMgf);
		}

		return result;
	}

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public T LaplaceTransform(T s)
		=> T.Exp(LogLaplaceTransform(s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public T LogLaplaceTransform(T s)
	{
		MathGuard.ThrowIfNegative(s);
		return LogMomentGeneratingFunction(-s);
	}

	private T EvaluateLogMgfNearZero(T t)
	{
		var correction = new CompensatedSum<T>();

		for (var i = 0; i < ComponentCount; i++)
		{
			var weight = _probabilities[i];

			if (T.IsZero(weight))
				continue;

			var ratio = t / _rates[i];

			correction.Add(weight * ratio / (T.One - ratio));
		}

		return T.LogP1(correction.Value);
	}

	#endregion
}
