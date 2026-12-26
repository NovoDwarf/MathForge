using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

/// <summary>Evaluates probability functions for the Wigner semicircle distribution centered at zero.</summary>
public sealed partial class WignerSemicircleFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T TailExpansionThreshold = T.CreateChecked(1e-3);
	private static readonly T LogTwo = Logs<T>.NaturalTwo;
	private static readonly T LogPi = Maths<T>.LnPi;
	private static readonly T LogFourOverThreePi = T.Log(Numbers<T>.Four / (Numbers<T>.Three * T.Pi));

	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	
	private readonly T _logRadius;
	private readonly T _logStandardDeviation;
	private readonly T _logPeakDensity;

	/// <summary>Initializes the wigner semicircle distribution functions.</summary>
	public WignerSemicircleFunctions(T radius)
	{
		MathGuard.ThrowIfNotFinite(radius);
		MathGuard.ThrowIfNegativeOrZero(radius);

		Radius = radius;

		_logRadius = T.Log(radius);
		_logStandardDeviation = _logRadius - LogTwo;
		_logPeakDensity = LogTwo - LogPi - _logRadius;

		StandardDeviation = Radius * Fractions<T>.Half;
		Moments = new(
			Mean: T.Zero,
			Variance: StandardDeviation * StandardDeviation,
			Skewness: T.Zero,
			ExcessKurtosis: -T.One);
	}

	/// <summary>The radius of the semicircle.</summary>
	public T Radius { get; }

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Radius, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => -Radius;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Radius;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => T.Zero;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => T.Zero;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.Zero;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The largest value of the density.</summary>
	public T PeakDensity => T.Exp(_logPeakDensity);

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _logRadius + LogPi - Fractions<T>.Half;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	#region Transformations

	/// <summary>Maps a value to normalized coordinates.</summary>
	[Pure]
	public T Normalize(T x)
		=> x / Radius;

	/// <summary>Restores a value from normalized coordinates.</summary>
	[Pure]
	public T Denormalize(T x)
		=> x * Radius;

	#endregion

	#region Numerical Helpers

	private T EvaluateLogTail(T absolute)
	{
		var distance = Radius - absolute;
		var delta = distance / Radius;

		if (NumericUtils.GreaterThanOrEqual(delta, TailExpansionThreshold))
			return StandardWignerSemicircleFunctions<T>.LogSurvivalFunction(absolute / Radius);
		
		// For delta = 1 - abs(x)/R:
		//
		// S(1 - delta) =
		// 4*sqrt(2)/(3*pi) * delta^(3/2)
		// * correction(delta).

		var logDelta = T.Log(distance) - _logRadius;
		return LogFourOverThreePi + Fractions<T>.Half * LogTwo + Fractions<T>.ThreeHalves * logDelta + T.LogP1(EvaluateTailCorrection(delta));
	}

	private static T EvaluateTailCorrection(T delta)
	{
		// correction(delta) =
		// 1 - 3*delta/20
		//   - 3*delta²/224
		//   - delta³/384
		//   - 15*delta⁴/22528
		//   - 21*delta⁵/106496
		//   + O(delta⁶).
		//
		// Return correction(delta) - 1 for LogP1.

		return delta *
			(
				-Numbers<T>.Three / T.CreateChecked(20) + delta *
				(
					-Numbers<T>.Three / T.CreateChecked(224) + delta *
					(
						-T.One / T.CreateChecked(384) + delta *
						(
							-T.CreateChecked(15) / T.CreateChecked(22528)
							- delta * T.CreateChecked(21) / T.CreateChecked(106496)
						)
					)
				)
			);
	}

	#endregion
}
