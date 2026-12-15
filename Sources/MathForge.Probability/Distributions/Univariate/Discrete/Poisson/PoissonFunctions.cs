using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Provides probability, quantile and moment functions
/// for the Poisson distribution.
/// </summary>
public static class PoissonFunctions
{
	#region Probability Functions

	/// <summary>
	/// Calculates the probability mass.
	/// </summary>
	[Pure]
	public static T ProbabilityMass<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(k, lambda));

	/// <summary>
	/// Calculates the natural logarithm of the probability mass.
	/// </summary>
	[Pure]
	public static T LogProbabilityMass<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		
		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.Zero || !T.IsFinite(k) || !T.IsInteger(k))
			return T.NegativeInfinity;

		if (T.IsZero(lambda))
			return T.IsZero(k) ? T.Zero : T.NegativeInfinity;

		if (T.IsZero(k))
			return -lambda;

		if (k < Constants<T>.AsymptoticThreshold)
			return T.Min(T.Zero, k * T.Log(lambda) - lambda - LogGammaFunction.Calculate(k + T.One));

		var deviance = DevianceFunctions.Calculate(k, lambda);
		var correction = StirlingFunctions.LogCorrection(k);

		return T.Min(
			T.Zero,
			-deviance
			- correction
			- Fractions<T>.Half * (Maths<T>.LnTau + T.Log(k)));
	}

	/// <summary>
	/// Calculates the cumulative distribution function.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(k, lambda));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);

		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.Zero)
			return T.NegativeInfinity;

		if (T.IsZero(lambda) || T.IsPositiveInfinity(k))
			return T.Zero;

		k = T.Floor(k);

		if (T.IsZero(k))
			return -lambda;

		return RegularizedGamma.LogQ(k + T.One, lambda);
	}

	#endregion

	/// <summary>
	/// Calculates the smallest integer whose cumulative probability
	/// is greater than or equal to the specified probability.
	/// </summary>
	[Pure]
	public static TInteger Quantile<TInteger, TReal>(TReal p, TReal lambda)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNotProbability(p);

		if (TReal.IsZero(lambda) || TReal.IsZero(p))
			return TInteger.Zero;

		if (p == TReal.One)
			throw new OverflowException("The quantile is infinite.");

		var maximum = BigInteger.CreateChecked(
			Floats<TReal>.MaxSafeInteger);

		if (lambda >= Floats<TReal>.MaxSafeInteger)
			throw new ArithmeticException("Lambda exceeds the numerical range.");

		var upperTail = p > Fractions<TReal>.Half;

		var target = upperTail
			? TReal.LogP1(-p)
			: TReal.Log(p);

		bool Predicate(BigInteger k)
		{
			var value = TReal.CreateChecked(k);

			return upperTail
				? LogSurvivalFunction(value, lambda) <= target
				: LogCumulativeDistribution(value, lambda) >= target;
		}

		var initialUpper = BigInteger.CreateChecked(TReal.Clamp(TReal.Ceiling(lambda + TReal.Sqrt(lambda)), TReal.One, Floats<TReal>.MaxSafeInteger));
		var (lower, upper) = ExponentialSearch.Bracket(Predicate, initialUpper, maximum);
		var result = Bisection.LowerBound(Predicate, lower, upper);

		return TInteger.CreateChecked(result);
	}

	#region Reliability

	/// <summary>
	/// Calculates the probability of observing more than k events.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(k, lambda));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T k, T lambda) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		
		if (T.IsNaN(k))
			return T.NaN;

		if (k < T.Zero)
			return T.Zero;

		if (T.IsZero(lambda) || T.IsPositiveInfinity(k))
			return T.NegativeInfinity;

		k = T.Floor(k);

		if (T.IsZero(k))
			return LogMath.LogOneMinusExp(-lambda);

		return RegularizedGamma.LogP(k + T.One, lambda);
	}

	#endregion

	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T lambda) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);

		if (T.IsZero(lambda))
			return UnivariateMoments<T>.Zero;

		return new UnivariateMoments<T>(
			Mean: lambda,
			Variance: lambda,
			Skewness: T.One / T.Sqrt(x: lambda),
			ExcessKurtosis: T.One / lambda);
	}

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => lambda,
			2 => lambda * (lambda + T.One),
			3 => lambda * (T.FusedMultiplyAdd(lambda, lambda + Numbers<T>.Three, T.One)),
			_ => MomentMath.RawMomentFromCumulants(_ => lambda, order)
		};
	}

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 or 3 => lambda,
			4 => lambda * T.FusedMultiplyAdd(Numbers<T>.Three, lambda, T.One),
			_ => MomentMath.CentralMomentFromCumulants(_ => lambda, order)
		};
	}

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (T.IsZero(lambda))
			return T.NaN;

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => T.One / T.Sqrt(lambda),
			4 => Numbers<T>.Three + T.One / lambda,
			_ => MomentMath.StandardizedMomentFromCumulants(_ => lambda, order)
		};
	}

	#region Factorial Moments

	/// <summary>
	/// Calculates the falling factorial moment.
	/// </summary>
	[Pure]
	public static T FactorialMoment<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegative(order);

		return IntegerPower.Calculate(lambda, order);
	}

	/// <summary>
	/// Calculates the natural logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public static T LogFactorialMoment<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return T.CreateChecked(order) * T.Log(lambda);
	}

	#endregion

	/// <summary>
	/// Calculates the cumulant of the specified order.
	/// </summary>
	[Pure]
	public static T Cumulant<T>(T lambda, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return lambda;
	}

	#region Generating Functions

	/// <summary>
	/// Calculates the probability generating function.
	/// </summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(T lambda, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(lambda, z));

	/// <summary>
	/// Calculates the natural logarithm of the probability
	/// generating function.
	/// </summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(T lambda, T z) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);
		MathArgumentException.ThrowIfNotProbability(z);

		return lambda * (z - T.One);
	}

	#endregion
	
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The threshold for asymptotic approximations.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);
	}
}
