using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Exceptions;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	#region Raw Moments

	/// <summary>
	/// Calculates a logarithmic raw moment from logarithmic factorial moments.
	/// </summary>
	[Pure]
	public static T LogRawMomentFromLogFactorialMoments<T>(Func<int, T> logFactorialMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(logFactorialMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.Zero;
			case 1: return logFactorialMoment(1);
		}

		var coefficients = new T[checked(order + 1)];
		var logarithms = new T[coefficients.Length];

		Array.Fill(coefficients, T.NegativeInfinity);

		coefficients[0] = T.Zero;

		for (var k = 1; k <= order; k++)
			logarithms[k] = T.Log(T.CreateChecked(k));

		for (var n = 1; n <= order; n++)
		{
			for (var k = n; k > 0; k--)
				coefficients[k] = LogMath.LogAddExp(logarithms[k] + coefficients[k], coefficients[k - 1]);
			
			coefficients[0] = T.NegativeInfinity;
		}

		var result = T.NegativeInfinity;

		for (var k = 1; k <= order; k++)
		{
			var moment = logFactorialMoment(k);

			if (T.IsNegativeInfinity(moment))
				continue;

			result = LogMath.LogAddExp(result, coefficients[k] + moment);
		}

		return result;
	}

	/// <summary>
	/// Calculates a logarithmic raw moment from nonnegative cumulants.
	/// </summary>
	[Pure]
	public static T LogRawMomentFromLogCumulants<T>(ReadOnlySpan<T> logCumulants, int order) where T : IFloatingPointIeee754<T>
		=> LogMomentFromLogCumulants(logCumulants, order, false);

	#endregion

	#region Central Moments

	/// <summary>
	/// Calculates a central moment from logarithmic raw moments.
	/// </summary>
	[Pure]
	public static T CentralMomentFromLogRawMoments<T>(Func<int, T> logRawMoment, int order) where T : IFloatingPointIeee754<T>
		=> LogCentralMomentFromLogRawMoments(logRawMoment, order).ToValue();

	/// <summary>
	/// Calculates a signed logarithmic central moment
	/// from nonnegative logarithmic raw moments.
	/// </summary>
	[Pure]
	public static SignedLog<T> LogCentralMomentFromLogRawMoments<T>(Func<int, T> logRawMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(logRawMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return SignedLog<T>.One;
			case 1: return SignedLog<T>.Zero;
		}

		var logMean = logRawMoment(1);

		if (T.IsNegativeInfinity(logMean))
			return new SignedLog<T>(T.One, logRawMoment(order));

		var positive = T.NegativeInfinity;
		var negative = T.NegativeInfinity;

		var logCoefficient = T.Zero;

		for (long k = 0; k <= order; k++)
		{
			var power = order - k;

			var logMoment = k switch
			{
				0 => T.Zero,
				1 => logMean,
				_ => logRawMoment((int)k)
			};

			var term = logCoefficient + logMoment;

			if (power != 0)
				term += T.CreateChecked(power) * logMean;

			if ((power & 1) == 0)
				positive = LogMath.LogAddExp(positive, term);
			else
				negative = LogMath.LogAddExp(negative, term);

			if (k < order)
				logCoefficient += LogMath.LogRatio(T.CreateChecked(order - k), T.CreateChecked(k + 1));
			
		}

		var result = new SignedLog<T>(T.One, positive) - new SignedLog<T>(T.One, negative);

		if ((order & 1) == 0 && NumericUtils.LessThan(result.Sign, T.Zero))
			return SignedLog<T>.NaN;

		return result;
	}

	/// <summary>
	/// Calculates a logarithmic central moment from nonnegative cumulants.
	/// </summary>
	[Pure]
	public static T LogCentralMomentFromLogCumulants<T>(ReadOnlySpan<T> logCumulants, int order) where T : IFloatingPointIeee754<T>
		=> LogMomentFromLogCumulants(logCumulants, order, true);

	/// <summary>
	/// Calculates a signed logarithmic central moment
	/// from logarithmic factorial moments.
	/// </summary>
	[Pure]
	public static SignedLog<T> LogCentralMomentFromLogFactorialMoments<T>(Func<int, T> logFactorialMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(logFactorialMoment);
		return LogCentralMomentFromLogRawMoments<T>(k => LogRawMomentFromLogFactorialMoments(logFactorialMoment, k), order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>
	/// Calculates a signed logarithmic standardized moment
	/// from logarithmic raw moments.
	/// </summary>
	[Pure]
	public static SignedLog<T> LogStandardizedMomentFromLogRawMoments<T>(Func<int, T> logRawMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(logRawMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return SignedLog<T>.One;

		var variance = LogCentralMomentFromLogRawMoments(
			logRawMoment, 2);

		if (!(NumericUtils.GreaterThan(variance.Sign, T.Zero)) || variance.IsNaN)
			return SignedLog<T>.NaN;

		switch (order)
		{
			case 1: return SignedLog<T>.Zero;
			case 2: return SignedLog<T>.One;
			default:
			{
				var moment = LogCentralMomentFromLogRawMoments(logRawMoment, order);
				return moment.Scale(-Fractions<T>.Half * T.CreateChecked(order) * variance.LogMagnitude);
			}
		}
	}

	#endregion

	#region Numerical Functions

	private static T LogMomentFromLogCumulants<T>(ReadOnlySpan<T> logCumulants, int order, bool centered) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (centered && order == 1)
			return T.NegativeInfinity;

		MathGuard.ThrowIfLessThanOrEqual(logCumulants.Length, order, MathGuardExceptionKind.Argument, nameof(logCumulants), "Insufficient cumulants.");
		
		var moments = new T[checked(order + 1)];

		moments[0] = T.Zero;

		for (var n = 1; n <= order; n++)
		{
			var result = T.NegativeInfinity;
			var logCoefficient = T.Zero;

			for (var k = 1; k <= n; k++)
			{
				var cumulant = centered && k == 1
					? T.NegativeInfinity
					: logCumulants[k];

				var previous = moments[n - k];

				if (!T.IsNegativeInfinity(cumulant) && !T.IsNegativeInfinity(previous))
					result = LogMath.LogAddExp(result, logCoefficient + cumulant + previous);
				
				if (k < n)
					logCoefficient += LogMath.LogRatio(T.CreateChecked(n - k), T.CreateChecked(k));
			}

			moments[n] = result;
		}

		return moments[order];
	}

	#endregion
}