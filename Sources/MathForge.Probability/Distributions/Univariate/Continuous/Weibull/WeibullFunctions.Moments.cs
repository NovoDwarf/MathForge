using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Weibull;

public sealed partial class WeibullFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	/// <summary>
	/// Calculates logarithmic unit-scale moment characteristics.
	/// </summary>
	[Pure]
	private static (T LogMean, T LogVariance, T Skewness, T ExcessKurtosis) CalculateStandardMoments(T shape)
	{
		if (shape == T.One)
			return (T.Zero, T.Zero, Numbers<T>.Two, Numbers<T>.Six);

		var inverse = T.One / shape;

		if (shape >= Constants.LargeShapeThreshold)
			return CalculateLargeShapeMoments(shape, inverse);

		var l1 = LogGammaP1Function.Calculate(inverse);
		var l2 = LogGammaP1Function.Calculate(Numbers<T>.Two / shape);
		var l3 = LogGammaP1Function.Calculate(Numbers<T>.Three / shape);
		var l4 = LogGammaP1Function.Calculate(Numbers<T>.Four / shape);

		var d2 = T.FusedMultiplyAdd(-Numbers<T>.Two, l1, l2);
		var logVariance = T.FusedMultiplyAdd(Numbers<T>.Two, l1, LogMath.LogExpM1(d2));
		var moments = MomentMath.FromLogRawMoments(l1, l2, l3, l4);

		return (l1, logVariance, moments.Skewness, moments.ExcessKurtosis);
	}

	/// <summary>
	/// Calculates asymptotic moment characteristics
	/// for large shape parameters.
	/// </summary>
	[Pure]
	private static (T LogMean, T LogVariance, T Skewness, T ExcessKurtosis) CalculateLargeShapeMoments(T shape, T inverse)
	{
		var logMean = LogGammaP1Function.Calculate(inverse);
		var logVariance = T.FusedMultiplyAdd(-Numbers<T>.Two, T.Log(shape), Constants.LogZetaTwo);

		return (logMean, logVariance, Constants.LimitSkewness, Constants.LimitExcessKurtosis);
	}

	#endregion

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
			1 => LogMean,
			_ => MomentMath.ScaleLogMoment(LogStandardRawMoment(order), _logScale, order)
		};
	}

	/// <summary>Calculates a logarithmic unit-scale raw moment.</summary>
	[Pure]
	private T LogStandardRawMoment(int order)
	{
		return order switch
		{
			0 => T.Zero,
			1 => _logStandardMean,
			_ => LogGammaP1Function.Calculate(T.CreateChecked(order) / Shape)
		};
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
			_ => LogCentralMoment(order).ToValue()
		};
	}

	/// <summary>
	/// Calculates a central moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return SignedLog<T>.One;
			case 1: return SignedLog<T>.Zero;
			case 2: return new SignedLog<T>(T.One, LogVariance);
		}

		if (IsExponential)
			return new SignedLog<T>(T.One, MomentMath.ScaleLogMoment(StandardExponentialFunctions.LogCentralMoment<T>(order), _logScale, order));

		if (order > 4)
			return LogStandardCentralMoment(order).Scale(T.CreateChecked(order) * _logScale);

		var moment = order == 3
			? Skewness
			: Kurtosis;

		return SignedLog<T>.FromValue(moment).Scale(T.CreateChecked(order) * LogStandardDeviation);
	}

	/// <summary>
	/// Calculates a unit-scale central moment
	/// in signed logarithmic representation.
	/// </summary>
	[Pure]
	private SignedLog<T> LogStandardCentralMoment(int order)
		=> MomentMath.LogCentralMomentFromLogRawMoments<T>(LogStandardRawMoment, order);

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => Kurtosis,
			_ => LogStandardizedMoment(order).ToValue()
		};
	}

	/// <summary>
	/// Calculates a standardized moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0:
			case 2: return SignedLog<T>.One;
			case 1: return SignedLog<T>.Zero;
			case 3: return SignedLog<T>.FromValue(Skewness);
			case 4: return SignedLog<T>.FromValue(Kurtosis);
		}

		if (IsExponential)
			return new SignedLog<T>(T.One, StandardExponentialFunctions.LogCentralMoment<T>(order));

		return LogStandardCentralMoment(order).Scale(-Fractions<T>.Half * T.CreateChecked(order) * _logStandardVariance);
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
			_ => LogCumulant(order).ToValue()
		};
	}

	/// <summary>
	/// Calculates a cumulant in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return new SignedLog<T>(T.One, LogMean);
			case 2: return new SignedLog<T>(T.One, LogVariance);
		}

		return IsExponential 
			? new SignedLog<T>(T.One, MomentMath.ScaleLogMoment(StandardExponentialFunctions.LogCumulant<T>(order), _logScale, order)) 
			: SignedLog<T>.FromValue(StandardizedCumulant(order)).Scale(T.CreateChecked(order) * LogStandardDeviation);
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return Skewness;
			case 4: return ExcessKurtosis;
		}

		return IsExponential 
			? StandardExponentialFunctions.Cumulant<T>(order) 
			: MomentMath.CumulantFromCentralMoments(StandardizedMoment, order);
	}

	#endregion
}
