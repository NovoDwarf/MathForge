using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

public sealed partial class HypoexponentialFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private UnivariateMoments<T> CalculateNormalizedMoments()
	{
		var sum1 = new CompensatedSum<T>();
		var sum2 = new CompensatedSum<T>();
		var sum3 = new CompensatedSum<T>();
		var sum4 = new CompensatedSum<T>();

		for (var i = 0; i < StageCount; i++)
		{
			var scale = _rates.NormalizedScale(i);
			var square = scale * scale;

			sum1.Add(scale);
			sum2.Add(square);
			sum3.Add(square * scale);
			sum4.Add(square * square);
		}

		return MomentMath.FromCumulants(sum1.Value, sum2.Value, Numbers<T>.Two * sum3.Value, Numbers<T>.Six * sum4.Value);
	}

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean,
			_ => T.Exp(LogRawMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => _logMean,
			_ => MomentMath.ScaleLogMoment(CalculateLogNormalizedRawMoment(order), -_rates.LogMinimum, order)
		};
	}

	private T CalculateLogNormalizedRawMoment(int order)
	{
		if (IsErlang)
			return LogGammaRatioFunction.Calculate(T.CreateChecked(StageCount), T.CreateChecked(order));
		
		var cumulants = CalculateLogNormalizedCumulants(order);
		return MomentMath.LogRawMomentFromLogCumulants<T>(cumulants, order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Variance,
			_ => T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => T.NegativeInfinity,
			2 => _logVariance,
			3 => MomentMath.ScaleLogMoment(T.Log(Skewness), _logStandardDeviation, order),
			4 => MomentMath.ScaleLogMoment(T.Log(Kurtosis), _logStandardDeviation, order),
			_ => MomentMath.ScaleLogMoment(CalculateLogNormalizedCentralMoment(order), -_rates.LogMinimum, order)
		};
	}

	private T CalculateLogNormalizedCentralMoment(int order)
	{
		if (IsExponential)
			return StandardExponentialFunctions.LogCentralMoment<T>(order);

		var cumulants = CalculateLogNormalizedCumulants(order);
		return MomentMath.LogCentralMomentFromLogCumulants<T>(cumulants, order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.One,
			1 => T.Zero,
			3 => Skewness,
			4 => Kurtosis,
			_ => T.Exp(LogStandardizedMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.Zero,
			1 => T.NegativeInfinity,
			3 => T.Log(Skewness),
			4 => T.Log(Kurtosis),
			_ => MomentMath.ScaleLogMoment(CalculateLogNormalizedCentralMoment(order), -_logNormalizedStandardDeviation, order)
		};
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Exp(LogCumulant(order))
		};
	}

	/// <summary>Calculates a logarithmic cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => _logMean,
			2 => _logVariance,
			_ => MomentMath.ScaleLogMoment(CalculateLogNormalizedCumulant(order), -_rates.LogMinimum, order)
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => T.Exp(MomentMath.ScaleLogMoment(CalculateLogNormalizedCumulant(order), -_logNormalizedStandardDeviation, order))
		};
	}

	private T CalculateLogNormalizedCumulant(int order)
	{
		switch (order)
		{
			case 1: return _logNormalizedMean;
			case 2: return _logNormalizedVariance;
		}

		var logFactorial =
			StandardExponentialFunctions.LogCumulant<T>(order);

		if (IsErlang)
			return logFactorial + T.Log(T.CreateChecked(StageCount));
		
		var exponent = T.CreateChecked(order);
		var sum = T.NegativeInfinity;

		foreach (var logScale in _rates.LogNormalizedScales)
			sum = LogMath.LogAddExp(sum, exponent * logScale);
		
		return logFactorial + sum;
	}

	private T[] CalculateLogNormalizedCumulants(int order)
	{
		var result = new T[checked(order + 1)];

		result[0] = T.NegativeInfinity;

		for (var i = 1; i <= order; i++)
			result[i] = CalculateLogNormalizedCumulant(i);

		return result;
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>
	/// Calculates the logarithmic moment generating function.
	/// </summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		if (t >= MinimumRate)
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(t))
			return T.NegativeInfinity;

		if (IsErlang)
			return T.CreateChecked(StageCount) * StandardExponentialFunctions.LogMomentGeneratingFunction(MinimumRate, t);
		
		var sum = new CompensatedSum<T>();

		foreach (var rate in _rates.Span)
			sum.Add(StandardExponentialFunctions.LogMomentGeneratingFunction(rate, t));
		
		return sum.Value;
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public T LaplaceTransform(T s)
		=> T.Exp(LogLaplaceTransform(s));

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public T LogLaplaceTransform(T s)
	{
		MathArgumentException.ThrowIfNegative(s);
		return LogMomentGeneratingFunction(-s);
	}

	#endregion
}
