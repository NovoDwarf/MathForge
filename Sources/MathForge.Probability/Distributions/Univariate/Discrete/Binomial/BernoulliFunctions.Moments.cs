using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public sealed partial class BernoulliFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Moments

	private UnivariateMoments<T> CalculateMoments()
	{
		if (IsDegenerate)
			return UnivariateMoments<T>.Degenerate(P);

		var variance = P * Q;

		return new UnivariateMoments<T>(
			P,
			variance,
			(Q - P) / StandardDeviation,
			T.One / variance - Numbers<T>.Six);
	}

	[Pure]
	private SignedLog<T> CalculateLogMomentFactor(int order)
	{
		var exponent = T.CreateChecked(order - 1);

		var first = new SignedLog<T>(T.One, exponent * _logQ);
		var second = new SignedLog<T>((order & 1) == 0 ? T.One : -T.One, exponent * _logP);

		return first + second;
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		// X^r = X for every positive integer r.
		return order == 0 ? T.One : P;
	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);
		return order == 0 ? T.Zero : _logP;
	}

	#endregion

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1 || IsDegenerate)
			return T.Zero;

		switch (order)
		{
			case 2: return Moments.Variance;
			case 3: return Moments.Variance * (Q - P);
			case 4: return Moments.Variance * (P * P + Q * Q);
		}

		if (IsSymmetric)
			return (order & 1) == 0 ? IntegerPower.Calculate(Half, order) : T.Zero;
		
		return CalculateLogMomentFactor(order).Scale(_logVariance).ToValue();
	}

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (IsDegenerate)
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric)
			return (order & 1) == 0 ? T.One : T.Zero;

		return CalculateLogMomentFactor(order).Scale(-T.CreateChecked(order - 2) * _logStandardDeviation).ToValue();
	}

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public T FactorialMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		// E[(X)_0] = 1
		// E[(X)_1] = p
		// E[(X)_r] = 0 for r >= 2.

		return order switch
		{
			0 => T.One,
			1 => P,
			_ => T.Zero
		};
	}

	/// <summary>
	/// Calculates the logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public T LogFactorialMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => _logP,
			_ => T.NegativeInfinity
		};
	}

	#endregion

	/// <summary>
	/// Calculates the cumulant of the specified order.
	/// </summary>
	[Pure]
	public T Cumulant(int order)
		=> BernoulliCumulants.Calculate(P, order);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.AreEqual(t, T.Zero) || NumericUtils.AreEqual(P, T.Zero))
			return T.Zero;

		if (NumericUtils.AreEqual(P, T.One))
			return t;

		if (T.IsPositiveInfinity(t))
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(t))
			return _logQ;

		if (NumericUtils.LessThanOrEqual(T.Abs(t), Half))
			return T.LogP1(P * T.ExpM1(t));

		return LogMath.LogAddExp(_logQ, _logP + t);
	}

	/// <summary>
	/// Calculates the cumulant generating function.
	/// </summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public T ProbabilityGeneratingFunction(T z)
	{
		if (T.IsNaN(z))
			return T.NaN;

		if (NumericUtils.AreEqual(z, T.One) || NumericUtils.AreEqual(P, T.Zero))
			return T.One;

		if (NumericUtils.AreEqual(P, T.One))
			return z;

		if (NumericUtils.GreaterThanOrEqual(z, Half) && NumericUtils.LessThanOrEqual(z, Two))
			return T.FusedMultiplyAdd(P, z - T.One, T.One);

		return T.FusedMultiplyAdd(P, z, Q);
	}

	/// <summary>
	/// Calculates the logarithmic probability generating function.
	/// </summary>
	[Pure]
	public T LogProbabilityGeneratingFunction(T z)
	{
		MathGuard.ThrowIfNotProbability(z);

		if (NumericUtils.AreEqual(z, T.One) || NumericUtils.AreEqual(P, T.Zero))
			return T.Zero;

		if (NumericUtils.AreEqual(z, T.Zero))
			return _logQ;

		if (NumericUtils.AreEqual(P, T.One))
			return T.Log(z);

		return LogMath.LogAddExp(_logQ, _logP + T.Log(z));
	}

	#endregion

	private T CalculateShannonEntropy()
	{
		if (IsDegenerate)
			return T.Zero;

		// H(X) = -p*log(p) - q*log(q).
		return -T.FusedMultiplyAdd(P, _logP, Q * _logQ);
	}
}
