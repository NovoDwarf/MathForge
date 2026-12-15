using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

public sealed partial class RademacherFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);
		return (order & 1) == 0 ? T.One : Mean;
	}

	/// <summary>Calculates a raw moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogRawMoment(int order)
		=> SignedLog<T>.FromValue(RawMoment(order));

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

	/// <summary>Calculates a central moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return SignedLog<T>.One;

		if (order == 1 || IsDegenerate)
			return SignedLog<T>.Zero;

		if (IsSymmetric)
		{
			return (order & 1) == 0
				? SignedLog<T>.One
				: SignedLog<T>.Zero;
		}

		var exponent = T.CreateChecked(order - 1);

		var positive = new SignedLog<T>(T.One, exponent * _logQ);
		var negative = new SignedLog<T>((order & 1) == 0 ? T.One : -T.One, exponent * _logP);
		var logScale = T.FusedMultiplyAdd(T.CreateChecked(order), Logs<T>.NaturalTwo, _logP + _logQ);

		return (positive + negative).Scale(logScale);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _bernoulli.StandardizedMoment(order);

	/// <summary>
	/// Calculates a standardized moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return SignedLog<T>.One;

		if (IsDegenerate)
			return SignedLog<T>.NaN;

		if (order == 1)
			return SignedLog<T>.Zero;

		if (order == 2)
			return SignedLog<T>.One;

		var logDeviation = Logs<T>.NaturalTwo + Fractions<T>.Half * (_logP + _logQ);

		return LogCentralMoment(order).Scale(-T.CreateChecked(order) * logDeviation);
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
			_ => T.ScaleB(_bernoulli.Cumulant(order), order)
		};
	}

	/// <summary>Calculates a cumulant in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<T> LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return SignedLog<T>.FromValue(Mean);

		if (IsDegenerate)
			return SignedLog<T>.Zero;

		if (order == 2)
			return new SignedLog<T>(T.One, Numbers<T>.Two * Logs<T>.NaturalTwo + _logP + _logQ);

		return SignedLog<T>.FromValue(_bernoulli.Cumulant(order)).Scale(T.CreateChecked(order) * Logs<T>.NaturalTwo);
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		if (IsDegenerate)
			return T.NaN;

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => MomentMath.CumulantFromCentralMoments<T>(StandardizedMoment, order)
		};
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

		if (T.IsZero(P))
			return -t;

		if (P == T.One)
			return t;

		if (T.IsInfinity(t))
			return T.PositiveInfinity;

		if (T.Abs(t) > Constants.MgfThreshold)
			return LogMath.LogAddExp(_logP + t, _logQ - t);

		var delta = T.FusedMultiplyAdd(P, T.ExpM1(t), Q * T.ExpM1(-t));
		return T.LogP1(delta);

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
		=> LogMomentGeneratingFunction(-s);

	#endregion
}
