using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Intervals;
using MathForge.Numerical.SpecialFunctions.Error;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Stable;

/// <summary>
/// Evaluates probability functions for the Lévy location-scale distribution.
/// </summary>
public sealed partial class LevyFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T LogSqrtTwoOverPi = Fractions<T>.Half * T.Log(Numbers<T>.Two / T.Pi);
	private static readonly T MedianFactor = T.One / (NormalConstants<T>.UpperQuartile * NormalConstants<T>.UpperQuartile);
	
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);

	private readonly T _logScale;
	private readonly T _logDensityNormalization;

	/// <summary>Initializes the levy functions.</summary>
	public LevyFunctions(T location, T scale)
	{
		MathGuard.ThrowIfNotFinite(location);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Location = location;
		Scale = scale;

		_logScale = T.Log(scale);
		_logDensityNormalization = Fractions<T>.Half * _logScale - T.Log(Maths<T>.SqrtTau);

		Median = TransformNormal(NormalConstants<T>.UpperQuartile);
		Moments = new UnivariateMoments<T>(
			Mean: T.PositiveInfinity,
			Variance: T.PositiveInfinity,
			Skewness: T.NaN,
			ExcessKurtosis: T.NaN);
	}

	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Location, T.Zero) && NumericUtils.AreEqual(Scale, T.One);

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => Location;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.PositiveInfinity;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => T.PositiveInfinity;

	/// <summary>The 0.5 quantile.</summary>
	public T Median { get; }

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => Location + Scale / Numbers<T>.Three;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.PositiveInfinity;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _logScale + Fractions<T>.Half * (T.One + T.Log(T.CreateChecked(16) * T.Pi) + Numbers<T>.Three * Maths<T>.EulerMascheroni);

	#endregion

	#region Transformations

	/// <summary>Calculates the transform normal.</summary>
	[Pure]
	internal T TransformNormal(T z)
		=> TransformNormal(Location, Scale, _logScale, z);

	/// <summary>Calculates the transform normal.</summary>
	[Pure]
	internal static T TransformNormal(T location, T scale, T logScale, T z)
	{
		if (T.IsNaN(z))
			return T.NaN;

		if (NumericUtils.AreEqual(z, T.Zero))
			return T.PositiveInfinity;

		if (T.IsInfinity(z))
			return location;

		var absolute = T.Abs(z);
		var squared = absolute * absolute;

		if (T.IsNormal(squared))
		{
			var distance = scale / squared;

			if (T.IsNormal(distance))
				return location + distance;
		}

		var logDistance = logScale - Numbers<T>.Two * T.Log(absolute);
		var value = T.Exp(logDistance);

		if (!T.IsPositiveInfinity(value))
			return location + value;

		var halfDistance =
			T.Exp(logDistance - Logs<T>.NaturalTwo);

		return Numbers<T>.Two * (halfDistance + location * Fractions<T>.Half);
	}

	#endregion

	#region Numerical Helpers

	private T CalculateLogDistance(T x)
	{
		var distance = x - Location;

		if (!T.IsPositiveInfinity(distance))
			return T.Log(distance);

		var halfDistance = x * Fractions<T>.Half - Location * Fractions<T>.Half;

		return T.Log(halfDistance) + Logs<T>.NaturalTwo;

	}

	private T CalculateLogNormalArgument(T x) 
		=> Fractions<T>.Half * (_logScale - CalculateLogDistance(x));

	private static T EvaluateLogSurvival(T logArgument)
	{
		// erf(z / sqrt(2)) =
		// sqrt(2 / pi) * z *
		// (1 - z² / 6 + z⁴ / 40 - z⁶ / 336 + ...)

		if (NumericUtils.LessThan(logArgument, -Numbers<T>.Four))
		{
			var squared = T.Exp(Numbers<T>.Two * logArgument);
			var correction = EvaluateSurvivalCorrection(squared);

			return LogSqrtTwoOverPi + logArgument + T.LogP1(correction);
		}

		var argument = T.Exp(logArgument);

		if (!NumericUtils.GreaterThan(argument, T.One))
			return T.Log(ErrorFunction.Calculate(argument / Roots<T>.SquareTwo));

		var logCumulative = Logs<T>.NaturalTwo + StandardNormalFunctions.LogSurvivalFunction(argument);

		return T.LogP1(-T.Exp(logCumulative));

	}

	private static T EvaluateSurvivalCorrection(T squared)
	{
		return squared *
			   (
				   -T.One / Numbers<T>.Six + squared *
				   (
					   T.One / T.CreateChecked(40) + squared *
					   (
						   -T.One / T.CreateChecked(336) + squared *
						   (
							   T.One / T.CreateChecked(3456)
							   - squared / T.CreateChecked(42240)
						   )
					   )
				   )
			   );
	}

	private static T InverseLogNormalSurvival(T logProbability)
	{
		var low = T.Zero;
		var high = T.Sqrt(-Numbers<T>.Two * logProbability);

		for (var i = 0; i < 128; i++)
		{
			var middle = low + (high - low) * Fractions<T>.Half;

			if (NumericUtils.AreEqual(middle, low) || NumericUtils.AreEqual(middle, high))
				break;

			var logSurvival =
				StandardNormalFunctions.LogSurvivalFunction(middle);

			if (NumericUtils.GreaterThan(logSurvival, logProbability))
				low = middle;
			else
				high = middle;
		}

		return high;
	}

	#endregion
}
