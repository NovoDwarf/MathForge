using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Combinatorics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>
/// Provides probability functions and statistical characteristics
/// of the standard exponential distribution.
/// </summary>
/// <remarks>
/// The standard exponential distribution has a unit rate parameter.
/// </remarks>
public static class StandardExponentialFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public static T ProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThan(x, T.Zero) ? T.NegativeInfinity : -x;
	}

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThanOrEqual(x, T.Zero) ? T.Zero : -T.ExpM1(-x);
	}

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThanOrEqual(x, T.Zero)
			? T.NegativeInfinity
			: LogMath.LogOneMinusExp(-x);
	}

	#endregion

	/// <summary>Calculates the quantile.</summary>
	[Pure]
	public static T Quantile<T>(T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotProbability(p);
		return T.IsZero(p) ? T.Zero : -T.LogP1(-p);
	}

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T x)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThanOrEqual(x, T.Zero) ? T.Zero : -x;
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public static T HazardFunction<T>(T x)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThan(x, T.Zero) ? T.Zero : T.One;
	}

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public static T LogHazardFunction<T>(T x)
		where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThan(x, T.Zero) ? T.NegativeInfinity : T.Zero;
	}

	/// <summary>Calculates the cumulative hazard.</summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T x) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(x);

	#endregion

	#region Moments

	/// <summary>
	/// Returns the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>() where T : IFloatingPointIeee754<T>
		=> Constants<T>.Moments;

	/// <summary>Calculates the natural logarithm of the moment around.</summary>
	[Pure]
	internal static SignedLog<T> LogMomentAround<T>(T logScale, T logCenter, int order) where T : IFloatingPointIeee754<T>
	{
		// Integration by parts gives M[k] = (-center)^k + k * scale * M[k-1].
		var moment = new SignedLog<T>(T.One, T.Zero);
		for (var k = 1; k <= order; k++)
		{
			var index = T.CreateChecked(k);
			var boundary = new SignedLog<T>((k & 1) == 0 ? T.One : -T.One, index * logCenter);
			moment = boundary + moment.Scale(T.Log(index) + logScale);
		}

		return moment;
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 or 1 => T.One,
			2 => Numbers<T>.Two,
			3 => Numbers<T>.Six,
			_ => T.Exp(LogRawMoment<T>(order))
		};
	}

	/// <summary>Calculates the logarithm of a raw moment.</summary>
	[Pure]
	public static T LogRawMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		return order <= 1
			? T.Zero
			: LogGammaFunction.Calculate(T.CreateChecked(order) + T.One);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.One,
			1 => T.Zero,
			3 => Numbers<T>.Two,
			4 => Numbers<T>.Nine,
			_ => T.Exp(LogCentralMoment<T>(order))
		};
	}

	/// <summary>Calculates the logarithm of a central moment.</summary>
	[Pure]
	public static T LogCentralMoment<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.Zero,
			1 => T.NegativeInfinity,
			3 => Logs<T>.NaturalTwo,
			_ => LogDerangementNumber.Calculate<T>(order)
		};
	}

	#endregion

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int order) where T : IFloatingPointIeee754<T>
		=> CentralMoment<T>(order);

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public static T Cumulant<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		return RawMoment<T>(order - 1);
	}

	/// <summary>Calculates the logarithm of a cumulant.</summary>
	[Pure]
	public static T LogCumulant<T>(int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		return LogRawMoment<T>(order - 1);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.GreaterThanOrEqual(t, T.One))
			return T.PositiveInfinity;

		return T.One / (T.One - t);
	}

	/// <summary>
	/// Calculates the logarithm of the moment generating function.
	/// </summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.GreaterThanOrEqual(t, T.One))
			return T.PositiveInfinity;

		return -T.LogP1(-t);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public static T LaplaceTransform<T>(T s) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(s);

		return MomentGeneratingFunction(-s);
	}

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public static T LogLaplaceTransform<T>(T s) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(s);

		return LogMomentGeneratingFunction(-s);
	}

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	internal static T LogMomentGeneratingFunction<T>(T rate, T t) where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.GreaterThanOrEqual(t, rate))
			return T.PositiveInfinity;

		if (NumericUtils.GreaterThan(t, rate / Numbers<T>.Two))
			return T.Log(rate) - T.Log(rate - t);

		if (NumericUtils.LessThan(t, -rate))
			return T.Log(rate) - T.Log(-t) - T.LogP1(rate / -t);

		return LogMomentGeneratingFunction(t / rate);
	}

	#endregion

	/// <summary>Returns the differential entropy.</summary>
	[Pure]
	public static T DifferentialEntropy<T>() where T : IFloatingPointIeee754<T>
		=> T.One;

	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>
		/// The moment characteristics of the standard
		/// exponential distribution.
		/// </summary>
		public static readonly UnivariateMoments<T> Moments = new(T.One, T.One, Numbers<T>.Two, Numbers<T>.Six);
	}
}
