using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public static partial class BinomialFunctions
{
	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(int n, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		
		var trials = T.CreateChecked(n);
		var q = T.One - p;

		var mean = trials * p;

		if (n == 0 || T.IsZero(p) || NumericUtils.AreEqual(p, T.One))
			return UnivariateMoments<T>.Degenerate(mean);

		var variance = mean * q;
		var deviation = T.Sqrt(variance);
		var skewness = (q - p) / deviation;
		var excessKurtosis = T.FusedMultiplyAdd(-Numbers<T>.Six, p * q, T.One) / variance;

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (n == 0 || NumericUtils.AreEqual(p, T.Zero))
			return T.Zero;

		if (NumericUtils.AreEqual(p, T.One))
			return IntegerPower.Calculate(T.CreateChecked(n), order);

		var mean = T.CreateChecked(n) * p;
		var variance = mean * (T.One - p);

		return order switch
		{
			1 => mean,
			2 => T.FusedMultiplyAdd(mean, mean, variance),
			_ => MomentMath.RawMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1 || n == 0 || NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(p, T.One))
			return T.Zero;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half) && (order & 1) != 0)
			return T.Zero;

		var variance = T.CreateChecked(n) * p * (T.One - p);

		return order switch
		{
			2 => variance,
			3 => Cumulant(n, p, 3),
			4 => T.FusedMultiplyAdd(Numbers<T>.Three * variance, variance, Cumulant(n, p, 4)),
			_ => MomentMath.CentralMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (n == 0 || NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(p, T.One))
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
		}

		if (NumericUtils.AreEqual(p, Fractions<T>.Half) && (order & 1) != 0)
			return T.Zero;

		var moments = CalculateMoments(n, p);

		return order switch
		{
			3 => moments.Skewness,
			4 => moments.Kurtosis,
			_ => MomentMath.StandardizedMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}

	#region Factorial Moments

	/// <summary>
	/// Calculates the falling factorial moment of the specified order.
	/// </summary>
	[Pure]
	public static T FactorialMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order > n || T.IsZero(p))
			return T.Zero;

		var result = T.One;

		for (var i = 0; i < order; i++)
			result *= T.CreateChecked(n - i) * p;

		return result;
	}

	/// <summary>
	/// Calculates the logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public static T LogFactorialMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order > n || NumericUtils.AreEqual(p, T.Zero))
			return T.NegativeInfinity;

		var sum = new CompensatedSum<T>();
		var logP = T.Log(p);

		for (var i = 0; i < order; i++)
			sum.Add(T.Log(T.CreateChecked(n - i)) + logP);

		return sum.Value;
	}

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static T Cumulant<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNegativeOrZero(order);

		if (n == 0)
			return T.Zero;

		return T.CreateChecked(n)
			   * BernoulliCumulants.Calculate(p, order);
	}

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(int n, T p, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(n, p, z));

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(int n, T p, T z) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);	
		MathGuard.ThrowIfNotProbability(z);

		if (n == 0 || NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(z, T.One))
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (NumericUtils.AreEqual(p, T.One))
			return trials * T.Log(z);

		if (NumericUtils.AreEqual(z, T.Zero))
			return trials * T.LogP1(-p);

		var logValue = LogMath.LogAddExp(T.LogP1(-p), T.Log(p) + T.Log(z));

		return trials * logValue;
	}

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(n, p, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		
		if (T.IsNaN(t))
			return T.NaN;

		if (n == 0 || NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (NumericUtils.AreEqual(p, T.One))
			return trials * t;

		if (NumericUtils.LessThanOrEqual(T.Abs(t), Fractions<T>.Half))
			return trials * T.LogP1(p * T.ExpM1(t));

		return trials * LogMath.LogAddExp(T.LogP1(-p), T.Log(p) + t);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(n, p, t);

	#endregion
}
