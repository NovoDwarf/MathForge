using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Provides moment and generating functions for the normal distribution.
/// </summary>
public static class NormalMomentFunctions
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(T mean, T standardDeviation, int order) where T : IFloatingPointIeee754<T>
		=> SignedLogRawMoment(mean, standardDeviation, order).ToValue();

	/// <summary>
	/// Calculates a raw moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public static SignedLog<T> SignedLogRawMoment<T>(T mean, T standardDeviation, int order) where T : IFloatingPointIeee754<T>
	{
		var magnitude = LogAbsoluteRawMoment(mean, standardDeviation, order);
		var sign = mean < T.Zero && (order & 1) != 0
			? -T.One
			: T.One;

		return new SignedLog<T>(sign, magnitude);
	}

	/// <summary>
	/// Calculates the logarithm of the absolute raw moment.
	/// </summary>
	[Pure]
	public static T LogAbsoluteRawMoment<T>(T mean, T standardDeviation, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.Zero;
			case 1: return T.Log(T.Abs(mean));
		}

		var logDeviation = T.Log(standardDeviation);

		if (T.IsZero(mean))
		{
			if ((order & 1) != 0)
				return T.NegativeInfinity;

			return MomentMath.ScaleLogMoment(StandardNormalFunctions.LogCentralMoment<T>(order), logDeviation, order);
		}

		var logMean = T.Log(T.Abs(mean));
		var logVariance = Numbers<T>.Two * logDeviation;

		var previous = T.Zero;
		var current = logMean;

		for (long n = 2; n <= order; n++)
		{
			var next = LogMath.LogAddExp(
				logMean + current,
				T.Log(T.CreateChecked(n - 1))
				+ logVariance
				+ previous);

			previous = current;
			current = next;
		}

		return current;
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(T standardDeviation, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);
		MathArgumentException.ThrowIfNegative(order);

		if ((order & 1) != 0)
			return T.Zero;

		return order switch
		{
			0 => T.One,
			2 => standardDeviation * standardDeviation,
			_ => T.Exp(LogCentralMoment(standardDeviation, order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public static T LogCentralMoment<T>(T standardDeviation, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if ((order & 1) != 0)
			return T.NegativeInfinity;

		return MomentMath.ScaleLogMoment(StandardNormalFunctions.LogCentralMoment<T>(order), T.Log(standardDeviation), order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> StandardNormalFunctions.StandardizedMoment<T>(order);

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public static T LogStandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> StandardNormalFunctions.LogStandardizedMoment<T>(order);

	#endregion

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(T mean, T standardDeviation, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mean);
		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => mean,
			2 => standardDeviation * standardDeviation,
			_ => T.Zero
		};
	}

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T mean, T standardDeviation, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(mean, standardDeviation, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T mean, T standardDeviation, T t) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mean);

		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);
		
		if (T.IsNaN(t))
			return T.NaN;

		if (T.IsZero(t))
			return T.Zero;

		if (T.IsInfinity(t))
			return T.PositiveInfinity;

		var half = Fractions<T>.Half;
		var z = standardDeviation * t;

		if (!T.IsInfinity(z))
			return t * T.FusedMultiplyAdd(standardDeviation, half * z, mean);

		var halfZ = (half * t) * standardDeviation;

		if (T.IsInfinity(halfZ))
			return T.PositiveInfinity;

		return t * T.FusedMultiplyAdd(standardDeviation, halfZ, mean);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T mean, T standardDeviation, T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(mean, standardDeviation, t);

	#endregion
}
