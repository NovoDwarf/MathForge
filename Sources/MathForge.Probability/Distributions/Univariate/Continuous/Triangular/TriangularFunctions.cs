using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Triangular;

/// <summary>Evaluates probability functions for the triangular distribution specified by two endpoints and a mode.</summary>
public sealed partial class TriangularFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T LogTwo = Logs<T>.NaturalTwo;
	private static readonly T SqrtTwo = Roots<T>.SquareTwo;
	private static readonly T SqrtEighteen = T.Sqrt(T.CreateChecked(18));
	
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	
	private readonly T _logWidth;
	private readonly T _logLeftWidth;
	private readonly T _logRightWidth;
	private readonly T _logPeakDensity;
	private readonly T _logStandardDeviation;
	private readonly T _meanFraction;
	private readonly T _standardDeviationFactor;

	/// <summary>Initializes the triangular functions.</summary>
	public TriangularFunctions(T minimum, T maximum, T mode)
	{
		MathGuard.ThrowIfNotFinite(minimum);

		MathGuard.ThrowIfNotFinite(maximum);
		MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);

		MathGuard.ThrowIfNotFinite(mode);
		MathGuard.ThrowIfNotInRange(mode, Interval.Closed(minimum, maximum));

		Minimum = minimum;
		Maximum = maximum;
		Mode = mode;

		Width = maximum - minimum;

		if (T.IsFinite(Width))
		{
			ModeProbability = (mode - minimum) / Width;
			ComplementaryModeProbability = (maximum - mode) / Width;
		}
		else
		{
			var halfWidth = maximum * Fractions<T>.Half - minimum * Fractions<T>.Half;

			ModeProbability = (mode * Fractions<T>.Half - minimum * Fractions<T>.Half) / halfWidth;
			ComplementaryModeProbability = (maximum * Fractions<T>.Half - mode * Fractions<T>.Half) / halfWidth;
		}

		_logWidth = LogDistance(maximum, minimum);
		_logLeftWidth = LogDistance(mode, minimum);
		_logRightWidth = LogDistance(maximum, mode);
		
		_logPeakDensity = LogTwo - _logWidth;

		_meanFraction = (T.One + ModeProbability) / Numbers<T>.Three;

		_standardDeviationFactor = T.Sqrt(T.One - ModeProbability * ComplementaryModeProbability) / SqrtEighteen;
		_logStandardDeviation = _logWidth + T.Log(_standardDeviationFactor);

		StandardDeviation = T.IsFinite(Width)
			? Width * _standardDeviationFactor
			: maximum * _standardDeviationFactor - minimum * _standardDeviationFactor;

		Moments = CalculateMoments();
	}

	/// <summary>The length of the support interval.</summary>
	public T Width { get; }

	/// <summary>The cumulative probability at the mode.</summary>
	public T ModeProbability { get; }

	/// <summary>The survival probability at the mode.</summary>
	public T ComplementaryModeProbability { get; }

	/// <summary>The slope of the density to the left of the mode.</summary>
	public T LeftSlope => IsDecreasing
		? T.NaN
		: T.Exp(_logPeakDensity - _logLeftWidth);

	/// <summary>The slope of the density to the right of the mode.</summary>
	public T RightSlope => IsIncreasing
		? T.NaN
		: -T.Exp(_logPeakDensity - _logRightWidth);

	#region Classification

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => NumericUtils.AreEqual(ModeProbability, ComplementaryModeProbability);

	/// <summary>Whether the density increases over its support.</summary>
	public bool IsIncreasing => NumericUtils.AreEqual(Mode, Maximum);

	/// <summary>Whether the density decreases over its support.</summary>
	public bool IsDecreasing => NumericUtils.AreEqual(Mode, Minimum);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public T Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode { get; }

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => IsSymmetric ? Mode : Quantile(Fractions<T>.Half);

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _logWidth - LogTwo + Fractions<T>.Half;

	/// <summary>The largest value of the density.</summary>
	public T PeakDensity => T.Exp(_logPeakDensity);

	#endregion

	private static T LogDistance(T upper, T lower)
	{
		var distance = upper - lower;

		if (T.IsFinite(distance))
			return T.Log(distance);

		var halfDistance = upper * Fractions<T>.Half - lower * Fractions<T>.Half;

		return T.Log(halfDistance) + LogTwo;
	}
}
