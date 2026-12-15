using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public static partial class BetaBinomialFunctions
{
	#region Moments

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(int n, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> CalculateMoments((long)n, alpha, beta);

	/// <summary>Calculates the mean, variance, skewness and excess kurtosis.</summary>
	[Pure]
	internal static UnivariateMoments<T> CalculateMoments<T>(long n, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		
		if (n == 0)
			return UnivariateMoments<T>.Degenerate(T.Zero);

		var trials = T.CreateChecked(n);

		var p = RatioMath.FractionOfSum(alpha, beta);
		var q = RatioMath.FractionOfSum(beta, alpha);

		var f = RatioMath.ReciprocalSum(alpha, beta, T.One);

		var mean = trials * p;

		var correction = T.FusedMultiplyAdd(
			trials - T.One, f, T.One);

		var variance = mean * q * correction;

		if (variance == T.Zero)
			return new UnivariateMoments<T>(mean, variance, T.NaN, T.NaN);

		var deviation = T.Sqrt(variance);

		var skewness = (q - p)
					   * T.FusedMultiplyAdd(Numbers<T>.Two * trials - T.One, f, T.One)
					   / ((T.One + f) * deviation);

		var excessKurtosis = CalculateExcessKurtosis(trials, p, q, f);

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	private static T CalculateExcessKurtosis<T>(T n, T p, T q, T f) where T : IFloatingPointIeee754<T>
	{
		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var six = Numbers<T>.Six;

		var pq = p * q;
		var difference = q - p;

		var nf = n * f;

		var a = T.One + nf - f;
		var b = T.One + f;
		var c = T.One + two * f;

		var polynomial =
			T.One
			+ six * nf
			- three * f
			+ six * nf * (nf - f)
			+ two * f * f;

		var numerator =
			difference * difference * polynomial
			- two * pq * a
			* (T.One + three * nf - f);

		return numerator / (n * pq * a * b * c);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(int n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
		=> FactorialMoment((long)n, alpha, beta, order);

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	internal static T FactorialMoment<T>(long n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order > n)
			return T.Zero;

		var result = T.One;

		for (var i = 0; i < order; i++)
		{
			var ratio = RatioMath.FractionOfSum(alpha + T.CreateChecked(i), beta);

			result *= T.CreateChecked(n - i) * ratio;

			if (!T.IsFinite(result) || T.IsZero(result))
				return T.Exp(LogFactorialMoment(n, alpha, beta, order));
		}

		return result;
	}

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(int n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
		=> LogFactorialMoment((long)n, alpha, beta, order);

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	internal static T LogFactorialMoment<T>(long n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order > n)
			return T.NegativeInfinity;

		var sum = new CompensatedSum<T>();

		for (var i = 0; i < order; i++)
		{
			var a = alpha + T.CreateChecked(i);

			sum.Add(T.Log(T.CreateChecked(n - i)) + RatioMath.LogFractionOfSum(a, beta));
		}

		return sum.Value;
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(int n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
		=> ProbabilityGeneratingFunction((long)n, alpha, beta, z);

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	internal static T ProbabilityGeneratingFunction<T>(long n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(n, alpha, beta, z));

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(int n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
		=> LogProbabilityGeneratingFunction((long)n, alpha, beta, z);

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	internal static T LogProbabilityGeneratingFunction<T>(long n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
		MathArgumentException.ThrowIfNotProbability(z);

		if (n == 0 || z == T.One)
			return T.Zero;

		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);

		if (z == T.Zero)
			return logMass;

		var logZ = T.Log(z);
		var logSum = logMass;

		for (long k = 0; k < n; k++)
		{
			logMass += LogForwardRatio(n, k, alpha, beta);

			var logTerm = T.FusedMultiplyAdd(T.CreateChecked(k + 1), logZ, logMass);

			logSum = LogMath.LogAddExp(logSum, logTerm);
		}

		return T.Min(T.Zero, logSum);
	}

	#endregion
}
