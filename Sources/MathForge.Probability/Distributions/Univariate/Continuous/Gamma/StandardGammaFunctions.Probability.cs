using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerical.Stability;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

public static partial class StandardGammaFunctions
{
	#region Probability Functions

	/// <summary>
	/// Calculates the probability density.
	/// </summary>
	[Pure]
	public static T ProbabilityDensity<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityDensity(shape, x));

	/// <summary>
	/// Calculates the natural logarithm of the probability density.
	/// </summary>
	[Pure]
	public static T LogProbabilityDensity<T>(T shape, T x)
		where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		return LogProbabilityDensity(shape, x, T.Log(x), LogGammaFunction.Calculate(shape));
	}

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	internal static T LogProbabilityDensity<T>(T shape, T x, T logX, T logGamma) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (T.IsZero(x) && T.IsNegativeInfinity(logX))
		{
			if (NumericUtils.LessThan(shape, T.One))
				return T.PositiveInfinity;

			if (NumericUtils.GreaterThan(shape, T.One))
				return T.NegativeInfinity;

			return T.Zero;
		}

		if (NumericUtils.AreEqual(shape, T.One))
			return -x;

		if (NumericUtils.GreaterThanOrEqual(shape, Constants<T>.AsymptoticThreshold) && NumericUtils.GreaterThan(x, T.Zero))
		{
			var deviance = DevianceFunctions.Calculate(shape, x);

			return -deviance
				   + Fractions<T>.Half * T.Log(shape)
				   - logX
				   - Maths<T>.LnSqrtTau
				   - StirlingFunctions.LogCorrection(shape);
		}

		return (shape - T.One) * logX - x - logGamma;
	}

	/// <summary>
	/// Calculates the cumulative distribution function.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(shape, x));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		return RegularizedGamma.LogP(shape, x);
	}

	#endregion

	/// <summary>
	/// Calculates the quantile of the specified probability.
	/// </summary>
	[Pure]
	public static T Quantile<T>(T shape, T p)
		where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
	{
		ValidateShape(shape);
		MathGuard.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.Zero;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(shape, T.One))
			return -T.LogP1(-p);

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Predicate(T x)
		{
			return upperTail
				? NumericUtils.LessThanOrEqual(RegularizedGamma.LogQ(shape, x), target)
				: NumericUtils.GreaterThanOrEqual(RegularizedGamma.LogP(shape, x), target);
		}

		var (lower, upper) = ExponentialSearch.Bracket(Predicate, T.Max(T.One, shape));

		if (T.IsPositiveInfinity(upper))
			return T.PositiveInfinity;

		return Bisection.LowerBound(Predicate, lower, upper, QuantileIterations);
	}

	#region Reliability

	/// <summary>
	/// Calculates the survival probability.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(shape, x));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		return RegularizedGamma.LogQ(shape, x);
	}

	/// <summary>
	/// Calculates the hazard function.
	/// </summary>
	[Pure]
	public static T HazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogHazardFunction(shape, x));

	/// <summary>
	/// Calculates the natural logarithm of the hazard function.
	/// </summary>
	[Pure]
	public static T LogHazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
	{
		ValidateShape(shape);

		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(shape, T.One) || T.IsPositiveInfinity(x))
			return T.Zero;

		if (T.IsZero(x))
		{
			return NumericUtils.LessThan(shape, T.One)
				? T.PositiveInfinity
				: T.NegativeInfinity;
		}

		if (NumericUtils.LessThanOrEqual(x - shape, T.One))
			return LogProbabilityDensity(shape, x) - LogSurvivalFunction(shape, x);

		var fraction = RegularizedGamma.UpperContinuedFraction(shape, x);

		return -T.Log(x) - T.Log(fraction);

	}

	/// <summary>
	/// Calculates the cumulative hazard function.
	/// </summary>
	[Pure]
	public static T CumulativeHazardFunction<T>(T shape, T x) where T : IFloatingPointIeee754<T>
		=> -LogSurvivalFunction(shape, x);

	#endregion
}
