using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Series.Summation;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Provides probability, moment and generating functions
/// for the Skellam distribution.
/// </summary>
public static class SkellamFunctions
{
	private const int MaxIterations = 1_000_000;

	#region Probability Functions

	/// <summary>
	/// Calculates the probability mass.
	/// </summary>
	[Pure]
	public static T ProbabilityMass<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(k, mu1, mu2));

	/// <summary>
	/// Calculates the natural logarithm of the probability mass.
	/// </summary>
	[Pure]
	public static T LogProbabilityMass<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mu1);
		MathArgumentException.ThrowIfNotFinite(mu2);

		MathArgumentException.ThrowIfNegativeOrZero(mu1);
		MathArgumentException.ThrowIfNegativeOrZero(mu2);

		if (T.IsNaN(k))
			return T.NaN;

		if (!T.IsFinite(k) || !T.IsInteger(k))
			return T.NegativeInfinity;

		if (k < T.Zero)
			return LogProbabilityMass(-k, mu2, mu1);

		var logProduct = T.Log(mu1) + T.Log(mu2);

		var root = T.Sqrt(mu1) * T.Sqrt(mu2);
		var twiceRoot = Numbers<T>.Two * root;

		var discriminant = T.Hypot(k, twiceRoot);
		var center = T.Floor(root * (twiceRoot / (discriminant + k)));

		EnsureIndexRepresentable(center);
		EnsureIndexRepresentable(center + k);

		var logCenter = PoissonFunctions.LogProbabilityMass(center + k, mu1) + PoissonFunctions.LogProbabilityMass(center, mu2);

		var sum = CenteredSeriesSummation.Sum(
			center,
			T.Zero,
			rightRatio: j =>
			{
				EnsureIndexRepresentable(j);
				EnsureIndexRepresentable(j + k);

				return T.Exp(logProduct - T.Log(j) - T.Log(j + k));
			},
			leftRatio: j => T.Exp(T.Log(j) + T.Log(j + k) - logProduct),
			Constants<T>.Tolerance,
			MaxIterations);

		return T.Min(T.Zero, logCenter + T.Log(sum));
	}

	/// <summary>
	/// Calculates the cumulative distribution function.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(k, mu1, mu2));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mu1);
		MathArgumentException.ThrowIfNotFinite(mu2);

		MathArgumentException.ThrowIfNegativeOrZero(mu1);
		MathArgumentException.ThrowIfNegativeOrZero(mu2);

		if (T.IsNaN(k))
			return T.NaN;

		if (T.IsNegativeInfinity(k))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(k))
			return T.Zero;

		return LogConditionalSum(T.Floor(k), mu1, mu2);
	}

	#endregion

	#region Reliability

	/// <summary>
	/// Calculates the survival probability.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(k, mu1, mu2));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
		=> LogCumulativeDistribution(-T.Floor(k) - T.One, mu2, mu1);

	#endregion

	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(T mu1, T mu2) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mu1);
		MathArgumentException.ThrowIfNotFinite(mu2);

		MathArgumentException.ThrowIfNegativeOrZero(mu1);
		MathArgumentException.ThrowIfNegativeOrZero(mu2);

		var mean = mu1 - mu2;
		var variance = mu1 + mu2;

		return MomentMath.FromCumulants(mean, variance, mean, variance);
	}

	/// <summary>
	/// Calculates the cumulant of the specified order.
	/// </summary>
	[Pure]
	public static T Cumulant<T>(T mu1, T mu2, int order) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mu1);
		MathArgumentException.ThrowIfNotFinite(mu2);

		MathArgumentException.ThrowIfNegativeOrZero(mu1);
		MathArgumentException.ThrowIfNegativeOrZero(mu2);
		
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return (order & 1) == 0
			? mu1 + mu2
			: mu1 - mu2;
	}

	#region Generating Functions

	/// <summary>
	/// Calculates the probability generating function.
	/// </summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(T mu1, T mu2, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(mu1, mu2, z));

	/// <summary>
	/// Calculates the natural logarithm of the probability
	/// generating function.
	/// </summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(T mu1, T mu2, T z) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(mu1);
		MathArgumentException.ThrowIfNotFinite(mu2);

		MathArgumentException.ThrowIfNegativeOrZero(mu1);
		MathArgumentException.ThrowIfNegativeOrZero(mu2);
		
		MathArgumentException.ThrowIfNotFinite(z);
		MathArgumentException.ThrowIfNegativeOrZero(z);

		if (z == T.One)
			return T.Zero;

		var delta = z - T.One;

		return T.FusedMultiplyAdd(mu1, delta, mu2 * (-delta / z));
	}

	#endregion

	#region Numerical Helpers

	private static T LogConditionalSum<T>(T k, T mu1, T mu2) where T : IFloatingPointIeee754<T>
	{
		var minimum = T.Max(T.Zero, -k);

		EnsureIndexRepresentable(minimum);
		EnsureIndexRepresentable(mu2);

		T LogTerm(T j)
		{
			EnsureIndexRepresentable(j);

			var limit = k + j;

			if (limit < T.Zero)
				return T.NegativeInfinity;

			EnsureIndexRepresentable(limit);

			return PoissonFunctions.LogProbabilityMass(j, mu2) + RegularizedGamma.LogQ(limit + T.One, mu1);
		}

		var initial = T.Max(minimum, T.Floor(mu2));

		return CenteredSeriesSummation.LogSum(
			LogTerm,
			initial,
			minimum,
			Constants<T>.Tolerance,
			MaxIterations);
	}

	private static void EnsureIndexRepresentable<T>(T value) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(value) || value > Floats<T>.MaxSafeInteger)
			throw new ArithmeticException("Summation exceeds the numerical range.");
	}

	#endregion
	
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The relative summation tolerance.</summary>
		public static readonly T Tolerance = Numbers<T>.Four * Floats<T>.MachineEpsilon;
	}
}
