using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

public sealed partial class BetaFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || NumericUtils.GreaterThan(x, T.One))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero))
			return LogBoundaryDensity(Alpha, Beta);

		if (NumericUtils.AreEqual(x, T.One))
			return LogBoundaryDensity(Beta, Alpha);

		if (IsUniform)
			return T.Zero;

		return (Alpha - T.One) * T.Log(x) + (Beta - T.One) * T.LogP1(-x) - _logBeta;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.One;

		return IsUniform ? x : RegularizedIncompleteBetaFunction.Calculate(x, Alpha, Beta);
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		return IsUniform ? T.Log(x) : RegularizedIncompleteBetaFunction.LogCalculate(x, Alpha, Beta);
	}

	[Pure]
	private static T LogBoundaryDensity(T shape, T oppositeShape)
	{
		if (NumericUtils.LessThan(shape, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.GreaterThan(shape, T.One))
			return T.NegativeInfinity;

		return T.Log(oppositeShape);
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero) || NumericUtils.AreEqual(p, T.One) || IsUniform)
			return p;

		if (IsSymmetric && NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Fractions<T>.Half;

		if (NumericUtils.LessThanOrEqual(p, Fractions<T>.Half))
		{
			var target = T.Log(p);
			return Bisection.LowerBoundRepresentable(x => NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(x), target), T.Zero, T.One);
		}

		var logSurvival = T.LogP1(-p);

		return Bisection.LowerBoundRepresentable(x => NumericUtils.LessThanOrEqual(LogSurvivalFunction(x), logSurvival), T.Zero, T.One);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.Zero;

		return IsUniform ? T.One - x : RegularizedIncompleteBetaFunction.Complement(x, Alpha, Beta);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, T.One))
			return T.NegativeInfinity;

		return IsUniform ? T.LogP1(-x) : RegularizedIncompleteBetaFunction.LogComplement(x, Alpha, Beta);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, T.One))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.One))
			return T.PositiveInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
