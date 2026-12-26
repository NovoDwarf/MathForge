using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerical.Stability;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public static partial class BinomialFunctions
{
	#region Probability Functions

	/// <summary>
	/// Calculates the probability mass at the specified number of successes.
	/// </summary>
	[Pure]
	public static T ProbabilityMass<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the probability mass.
	/// </summary>
	[Pure]
	public static T LogProbabilityMass<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		
		if (k < 0 || k > n)
			return T.NegativeInfinity;

		if (n == 0)
			return T.Zero;

		if (T.IsZero(p))
			return k == 0 ? T.Zero : T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return k == n ? T.Zero : T.NegativeInfinity;

		var trials = T.CreateChecked(n);

		if (k == 0)
			return trials * T.LogP1(-p);

		if (k == n)
			return trials * T.Log(p);

		var successes = T.CreateChecked(k);
		var failures = T.CreateChecked(n - k);
		var q = T.One - p;

		var correction = StirlingFunctions.Error(trials)
						 - StirlingFunctions.Error(successes)
						 - StirlingFunctions.Error(failures);

		var deviance = DevianceFunctions.Calculate(successes, trials * p)
					   + DevianceFunctions.Calculate(failures, trials * q);

		var logNormalization = Maths<T>.LnTau
							   + T.Log(successes)
							   + T.Log(failures)
							   - T.Log(trials);

		return T.Min(T.Zero, correction - deviance - Fractions<T>.Half * logNormalization);
	}

	/// <summary>
	/// Calculates the probability of at most k successes.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);

		if (k < 0)
			return T.NegativeInfinity;

		if (k >= n || T.IsZero(p))
			return T.Zero;

		if (NumericUtils.AreEqual(p, T.One))
			return T.NegativeInfinity;

		if (k == 0)
			return T.CreateChecked(n) * T.LogP1(-p);

		return RegularizedIncompleteBetaFunction.LogComplement(p, T.CreateChecked(k + 1), T.CreateChecked(n - k));
	}

	#endregion

	/// <summary>
	/// Calculates the smallest number of successes whose cumulative
	/// probability is greater than or equal to the specified probability.
	/// </summary>
	[Pure]
	public static int Quantile<T>(int n, T p, T probability) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);
		MathGuard.ThrowIfNotProbability(probability);

		if (n == 0 || T.IsZero(p))
			return 0;

		if (NumericUtils.AreEqual(p, T.One))
			return n;

		if (T.IsZero(probability))
			return 0;

		if (NumericUtils.AreEqual(probability, T.One))
			return n;

		if (NumericUtils.LessThanOrEqual(probability, Fractions<T>.Half))
		{
			var target = T.Log(probability);

			return Bisection.LowerBound(k => NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(n, k, p), target), 0, n);
		}

		var tail = T.LogP1(-probability);

		return Bisection.LowerBound(k => NumericUtils.LessThanOrEqual(LogSurvivalFunction(n, k, p), tail), 0, n);
	}

	#region Reliability

	/// <summary>
	/// Calculates the probability of more than k successes.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);
		MathGuard.ThrowIfNotProbability(p);

		if (k < 0)
			return T.Zero;

		if (k >= n || T.IsZero(p))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(p, T.One))
			return T.Zero;

		if (k == 0)
			return LogMath.LogOneMinusExp(T.CreateChecked(n) * T.LogP1(-p));

		return RegularizedIncompleteBetaFunction.LogCalculate(p, T.CreateChecked(k + 1), T.CreateChecked(n - k));
	}

	#endregion
}
