using System.Numerics;
using MathForge.Numerical.Combinatorics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

public static partial class HypergeometricFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass<T>(k, population, successes, draws));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);

		return LogProbabilityMassCore<T>(k, population, successes, draws);
	}

	private static T LogProbabilityMassCore<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (k < minimum || k > maximum)
			return T.NegativeInfinity;

		if (minimum == maximum)
			return T.Zero;

		var result =
			LogBinomialCoefficient.Calculate<T>(successes, k)
			+ LogBinomialCoefficient.Calculate<T>(population - successes, draws - k)
			- LogBinomialCoefficient.Calculate<T>(population, draws);

		return T.Min(T.Zero, result);
	}

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution<T>(k, population, successes, draws));

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);

		return LogCumulativeDistributionCore<T>(k, population, successes, draws);
	}

	private static T LogCumulativeDistributionCore<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (k < minimum)
			return T.NegativeInfinity;

		if (k >= maximum)
			return T.Zero;

		var mean = MeanCore<T>(population, successes, draws);

		if (NumericUtils.LessThan(T.CreateChecked(k), mean))
			return SumLowerTail<T>(k, population, successes, draws);

		var upper = SumUpperTail<T>(k + 1, population, successes, draws);

		if (NumericUtils.LessThanOrEqual(upper, Logs<T>.NegativeNaturalTwo))
			return LogMath.LogOneMinusExp(upper);

		return SumLowerTail<T>(k, population, successes, draws);
	}

	private static T SumLowerTail<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		var minimum = MinimumCore(population, successes, draws);

		var logMass = LogProbabilityMassCore<T>(k, population, successes, draws);
		var logSum = logMass;

		for (var j = k; j > minimum; j--)
		{
			logMass += LogBackwardRatio<T>(j, population, successes, draws);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return T.Min(T.Zero, logSum);
	}

	private static T SumUpperTail<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		var maximum = MaximumCore(successes, draws);

		var logMass = LogProbabilityMassCore<T>(k, population, successes, draws);
		var logSum = logMass;

		for (var j = k; j < maximum; j++)
		{
			logMass += LogForwardRatio<T>(j, population, successes, draws);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return T.Min(T.Zero, logSum);
	}

	private static T LogForwardRatio<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> LogMath.LogRatio(T.CreateChecked(successes - k), T.CreateChecked(k + 1))
		   + LogMath.LogRatio(T.CreateChecked(draws - k), T.CreateChecked(population - successes - draws + k + 1));

	private static T LogBackwardRatio<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> -LogForwardRatio<T>(k - 1, population, successes, draws);

	#endregion

	/// <summary>
	/// Calculates the smallest support point whose cumulative
	/// probability reaches the specified probability.
	/// </summary>
	[Pure]
	public static long Quantile<T>(T p, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);
		MathGuard.ThrowIfNotProbability(p);

		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (NumericUtils.AreEqual(p, T.Zero) || minimum == maximum)
			return minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return maximum;

		if (NumericUtils.LessThanOrEqual(p, Fractions<T>.Half))
		{
			var target = T.Log(p);

			return Bisection.LowerBound(k => NumericUtils.GreaterThanOrEqual(LogCumulativeDistributionCore<T>(k, population, successes, draws), target), minimum, maximum);
		}

		var tail = T.LogP1(-p);

		return Bisection.LowerBound(k => NumericUtils.LessThanOrEqual(LogSurvivalFunctionCore<T>(k, population, successes, draws), tail), minimum, maximum);
	}

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction<T>(k, population, successes, draws));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(population, successes, draws);

		return LogSurvivalFunctionCore<T>(k, population, successes, draws);
	}

	private static T LogSurvivalFunctionCore<T>(long k, long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (k < minimum)
			return T.Zero;

		if (k >= maximum)
			return T.NegativeInfinity;

		var mean = MeanCore<T>(population, successes, draws);

		if (NumericUtils.GreaterThanOrEqual(T.CreateChecked(k), mean))
			return SumUpperTail<T>(k + 1, population, successes, draws);

		var lower = SumLowerTail<T>(
			k, population, successes, draws);

		if (NumericUtils.LessThanOrEqual(lower, Logs<T>.NegativeNaturalTwo))
			return LogMath.LogOneMinusExp(lower);

		return SumUpperTail<T>(k + 1, population, successes, draws);
	}

	#endregion
}
