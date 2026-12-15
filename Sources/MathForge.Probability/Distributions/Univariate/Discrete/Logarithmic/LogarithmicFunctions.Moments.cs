using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

public static partial class LogarithmicFunctions
{
	#region Moments

	/// <summary>Calculates the arithmetic mean.</summary>
	[Pure]
	public static T Mean<T>(T p) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		
		var q = T.One - p;
		var normalization = -T.LogP1(-p);

		return (p / normalization) / q;
	}

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T p) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		
		if (p < Constants<T>.SmallParameterThreshold)
			return CalculateSmallParameterMoments(p);

		var q = T.One - p;
		var normalization = -T.LogP1(-p);

		// Raw moments of Y = q * X.
		var m1 = p / normalization;
		var m2 = m1;
		var m3 = m1 * (T.One + p);
		var m4 = m1 * T.FusedMultiplyAdd(p, p + Numbers<T>.Four, T.One);

		var moments = MomentMath.FromRawMoments(m1, m2, m3, m4);

		return new UnivariateMoments<T>(
			Mean: moments.Mean / q,
			Variance: moments.Variance / q / q,
			Skewness: moments.Skewness,
			ExcessKurtosis: moments.ExcessKurtosis);
	}

	private static UnivariateMoments<T> CalculateSmallParameterMoments<T>(
		T p)
		where T : IFloatingPointIeee754<T>
	{
		var normalization = -T.LogP1(-p);

		// Calculate normalized raw moments of Y = X - 1,
		// factoring out p to prevent premature underflow.
		var mass = p / normalization / Numbers<T>.Two;

		var m1 = new CompensatedSum<T>();
		var m2 = new CompensatedSum<T>();
		var m3 = new CompensatedSum<T>();
		var m4 = new CompensatedSum<T>();

		for (var k = 2; k <= Constants<T>.MaximumMomentTerms; k++)
		{
			var y = T.CreateChecked(k - 1);
			var y2 = y * y;

			m1.Add(y * mass);
			m2.Add(y2 * mass);
			m3.Add(y2 * y * mass);

			var term = y2 * y2 * mass;

			m4.Add(term);

			if (T.IsZero(mass) || term <= Floats<T>.MachineEpsilon * m4.Value)
				break;

			var current = T.CreateChecked(k);
			var next = T.CreateChecked(k + 1);

			mass *= p * (current / next);
		}

		var mean = p * m1.Value;

		var varianceFactor = T.FusedMultiplyAdd(
			-mean,
			m1.Value,
			m2.Value);

		var thirdFactor =
			m3.Value
			- Numbers<T>.Three * mean * m2.Value
			+ Numbers<T>.Two * mean * mean * m1.Value;

		var fourthFactor =
			m4.Value
			- Numbers<T>.Four * mean * m3.Value
			+ Numbers<T>.Six * mean * mean * m2.Value
			- Numbers<T>.Three * mean * mean * mean * m1.Value;

		var variance = p * varianceFactor;
		var deviation = T.Sqrt(p) * T.Sqrt(varianceFactor);
		var skewness = (thirdFactor / varianceFactor) / deviation;
		var excessKurtosis = ((fourthFactor / varianceFactor) / varianceFactor) / p - Numbers<T>.Three;

		return new UnivariateMoments<T>(T.One + mean, variance, skewness, excessKurtosis);
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean(p),
			_ => T.Exp(LogRawMoment(p, order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return MomentMath.LogRawMomentFromLogFactorialMoments<T>(r => LogFactorialMoment(p, r), order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1)
			return T.Zero;

		var moments = CalculateMoments(p);

		return order switch
		{
			2 => moments.Variance,
			3 => MomentMath.CentralMoment(moments.Skewness, moments.StandardDeviation, order),
			4 => MomentMath.CentralMoment(moments.Kurtosis, moments.StandardDeviation, order),
			_ => SignedLogCentralMoment(p, order).ToValue()
		};
	}

	/// <summary>
	/// Calculates a central moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public static SignedLog<T> SignedLogCentralMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => SignedLog<T>.One,
			1 => SignedLog<T>.Zero,
			<= 4 => SignedLog<T>.FromValue(CentralMoment(p, order)),
			_ => MomentMath.LogCentralMomentFromLogRawMoments<T>(r => LogRawMoment(p, r), order)
		};
	}

	#endregion

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return T.One;
			default:
			{
				var moments = CalculateMoments(p);

				return order switch
				{
					3 => moments.Skewness,
					4 => moments.Kurtosis,
					_ => MomentMath.LogStandardizedMomentFromLogRawMoments<T>(r => LogRawMoment(p, r), order).ToValue()
				};
			}
		}
	}

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogFactorialMoment(p, order));

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		var normalization = -T.LogP1(-p);
		var logQ = T.LogP1(-p);

		return T.FusedMultiplyAdd(
			T.CreateChecked(order - 1),
			T.Log(p) - logQ,
			LogGammaFunction.Calculate(T.CreateChecked(order)) + LogMath.LogRatio(p, normalization) - logQ);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		var moments = CalculateMoments(p);

		return order switch
		{
			1 => moments.Mean,
			2 => moments.Variance,
			3 => CentralMoment(p, order),
			_ => MomentMath.LogScaleCentralMoment(StandardizedCumulant(p, order), T.Log(moments.StandardDeviation), order)
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public static T StandardizedCumulant<T>(T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);
		MathArgumentException.ThrowIfGreaterThanOrEqual(p, T.One);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		var moments = CalculateMoments(p);

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => moments.Skewness,
			4 => moments.ExcessKurtosis,
			_ => MomentMath.CumulantFromCentralMoments<T>(r => StandardizedMoment(p, r), order)
		};
	}

	#endregion
}
