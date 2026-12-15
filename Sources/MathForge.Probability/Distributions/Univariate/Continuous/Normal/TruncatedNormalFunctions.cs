using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Evaluates probability functions for a normal variable conditioned to lie between two bounds.</summary>
public sealed partial class TruncatedNormalFunctions
{
	private static readonly Interval<double> ProbabilityInterval = Interval.Closed(0.0, 1.0);

	private readonly StandardTruncatedNormalFunctions<double> _functions;
	private readonly double _logScale;
	
	/// <summary>Initializes the truncated normal functions.</summary>
	public TruncatedNormalFunctions(double location, double scale, double minimum, double maximum)
	{
		MathArgumentException.ThrowIfNotFinite(location);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		MathArgumentException.ThrowIfIsNaN(minimum);
		MathArgumentException.ThrowIfIsNaN(maximum);
		MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

		Location = location;
		Scale = scale;

		Minimum = minimum;
		Maximum = maximum;

		_logScale = Math.Log(scale);

		Alpha = Standardize(minimum);
		Beta = Standardize(maximum);

		MathArgumentException.ThrowIfLessThanOrEqual(Beta, Alpha, nameof(maximum));

		_functions = new StandardTruncatedNormalFunctions<double>(Alpha, Beta);

		StandardMoments = _functions.Moments;
		StandardDeviation = Scale * _functions.StandardDeviation;
		Moments = CalculateMoments();
	}

	#region Parameters

	/// <summary>The location parameter.</summary>
	public double Location { get; }

	/// <summary>The scale parameter.</summary>
	public double Scale { get; }

	/// <summary>The first shape parameter.</summary>
	public double Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public double Beta { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public double LogNormalization => _functions.LogNormalization;

	#endregion

	#region Classification

	/// <summary>Whether the lower bound is finite.</summary>
	public bool IsLowerBounded => double.IsFinite(Minimum);

	/// <summary>Whether the upper bound is finite.</summary>
	public bool IsUpperBounded => double.IsFinite(Maximum);

	/// <summary>Whether the support has finite bounds.</summary>
	public bool IsBounded => IsLowerBounded && IsUpperBounded;

	/// <summary>Whether neither tail is truncated.</summary>
	public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => Location == 0.0 && Scale == 1.0;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public double Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public double Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>The normalizing factor.</summary>
	public double Normalization => _functions.Normalization;

	/// <summary>The expected value.</summary>
	public double Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public double Median => IsSymmetric ? Location : Quantile(0.5);

	/// <summary>A point at which the density or mass is maximal.</summary>
	public double Mode => Math.Clamp(Location, Minimum, Maximum);

	/// <summary>The square root of the variance.</summary>
	public double StandardDeviation { get; }

	/// <summary>The differential entropy.</summary>
	public double DifferentialEntropy => _functions.DifferentialEntropy + _logScale;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<double> Moments { get; }

	/// <summary>The moments in standard coordinates.</summary>
	public UnivariateMoments<double> StandardMoments { get; }

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public double Standardize(double x)
	{
		var difference = x - Location;

		if (double.IsInfinity(difference) && double.IsFinite(x))
			return x / Scale - Location / Scale;

		return difference / Scale;
	}

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public double Destandardize(double z) 
		=> Math.FusedMultiplyAdd(Scale, z, Location);

	#endregion
}
