using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Evaluates probability functions for a continuous uniform distribution on a bounded interval.</summary>
public sealed partial class UniformFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T LogTwo = Logs<T>.NaturalTwo;
	private static readonly T LogThree = Logs<T>.NaturalThree;
	private static readonly T SqrtTwelve = T.Sqrt(Numbers<T>.Twelve);
	
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	
	private readonly T _logWidth;
	private readonly T _logHalfWidth;
	private readonly T _logStandardDeviation;

	/// <summary>Initializes the uniform functions.</summary>
	public UniformFunctions(T minimum, T maximum)
	{
		MathGuard.ThrowIfNotFinite(minimum);
		MathGuard.ThrowIfNotFinite(maximum);
		MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);

		Minimum = minimum;
		Maximum = maximum;
		Width = maximum - minimum;

		_logWidth = CalculateLogDistance(maximum, minimum);
		_logHalfWidth = _logWidth - LogTwo;
		_logStandardDeviation = _logWidth - T.Log(SqrtTwelve);

		StandardDeviation = T.IsFinite(Width)
			? Width / SqrtTwelve
			: Maximum / SqrtTwelve - Minimum / SqrtTwelve;

		Moments = CalculateMoments();
	}

	/// <summary>The length of the support interval.</summary>
	public T Width { get; }

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Minimum, T.Zero) && NumericUtils.AreEqual(Maximum, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public T Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => Mean;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _logWidth;

	/// <summary>The 0.25 quantile.</summary>
	public T FirstQuartile => T.Lerp(Minimum, Maximum, Fractions<T>.Quarter);

	/// <summary>The 0.75 quantile.</summary>
	public T ThirdQuartile => T.Lerp(Minimum, Maximum, Fractions<T>.ThreeQuarters);

	/// <summary>The difference between the third and first quartiles.</summary>
	public T InterquartileRange => T.IsFinite(Width) ? Width * Fractions<T>.Half : Maximum * Fractions<T>.Half - Minimum * Fractions<T>.Half;

	/// <summary>The median distance from the median.</summary>
	public T MedianAbsoluteDeviation => InterquartileRange * Fractions<T>.Half;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	private static T CalculateLogDistance(T upper, T lower)
	{
		var distance = upper - lower;

		if (T.IsFinite(distance))
			return T.Log(distance);

		var halfDistance = upper * Fractions<T>.Half - lower * Fractions<T>.Half;

		return T.Log(halfDistance) + LogTwo;
	}
}
