using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Evaluates probability functions for a normal variable conditioned to lie between two bounds.</summary>
public sealed partial class TruncatedNormalFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);

	private readonly StandardTruncatedNormalFunctions<T> _functions;
	private readonly T _logScale;

	/// <summary>Initializes the truncated normal functions.</summary>
	public TruncatedNormalFunctions(T location, T scale, T minimum, T maximum)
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

		_logScale = T.Log(scale);

		Alpha = Standardize(minimum);
		Beta = Standardize(maximum);

		MathArgumentException.ThrowIfLessThanOrEqual(Beta, Alpha, nameof(maximum));

		_functions = new StandardTruncatedNormalFunctions<T>(Alpha, Beta);

		StandardMoments = _functions.Moments;
		StandardDeviation = Scale * _functions.StandardDeviation;
		Moments = CalculateMoments();
	}

	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public T LogNormalization => _functions.LogNormalization;

	#region Classification

	/// <summary>Whether the lower bound is finite.</summary>
	public bool IsLowerBounded => T.IsFinite(Minimum);

	/// <summary>Whether the upper bound is finite.</summary>
	public bool IsUpperBounded => T.IsFinite(Maximum);

	/// <summary>Whether the support has finite bounds.</summary>
	public bool IsBounded => IsLowerBounded && IsUpperBounded;

	/// <summary>Whether neither tail is truncated.</summary>
	public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => Location == T.Zero && Scale == T.One;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public T Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>The normalizing factor.</summary>
	public T Normalization => _functions.Normalization;

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => IsSymmetric ? Location : Quantile(Fractions<T>.Half);

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.Clamp(Location, Minimum, Maximum);

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _functions.DifferentialEntropy + _logScale;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The moments in standard coordinates.</summary>
	public UnivariateMoments<T> StandardMoments { get; }

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public T Standardize(T x)
	{
		var difference = x - Location;

		if (T.IsInfinity(difference) && T.IsFinite(x))
			return x / Scale - Location / Scale;

		return difference / Scale;
	}

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public T Destandardize(T z)
		=> T.FusedMultiplyAdd(Scale, z, Location);

	#endregion
}
