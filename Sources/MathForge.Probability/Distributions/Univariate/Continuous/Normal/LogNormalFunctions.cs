using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the log-normal distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed partial class LogNormalFunctions<T> where T : IFloatingPointIeee754<T>
{
	private readonly T _scaleSquared;
	private readonly T _logScale;
	private readonly T _logMean;
	private readonly T _logVariance;
	private readonly T _logStandardDeviation;
	private readonly T _logRelativeVariance;
	
	/// <summary>
	/// Initializes the log-normal distribution functions.
	/// </summary>
	/// <param name="location">The mean of the underlying normal distribution.</param>
	/// <param name="scale">The standard deviation of the underlying normal distribution.</param>
	public LogNormalFunctions(T location, T scale)
	{
		MathGuard.ThrowIfNotFinite(location);
		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Location = location;
		Scale = scale;

		_scaleSquared = scale * scale;
		_logScale = T.Log(scale);

		_logMean = CalculateLogRawMoment(1);
		_logRelativeVariance = CalculateLogRelativeVariance();
		_logStandardDeviation = T.FusedMultiplyAdd(Fractions<T>.Half, _logRelativeVariance, _logMean);
		_logVariance = Numbers<T>.Two * _logStandardDeviation;

		StandardDeviation = T.Exp(_logStandardDeviation);
		Moments = CalculateMoments();
	}
	/// <summary>Gets the location parameter.</summary>
	public T Location { get; }

	/// <summary>Gets the scale parameter.</summary>
	public T Scale { get; }
	
	/// <summary>Indicates whether the underlying normal distribution is standard.</summary>
	public bool IsStandard => T.IsZero(Location) && NumericUtils.AreEqual(Scale, T.One);

	#region Support

	/// <summary>Gets the lower bound of the support.</summary>
	public T Minimum => T.Zero;

	/// <summary>Gets the upper bound of the support.</summary>
	public T Maximum => T.PositiveInfinity;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public T Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public T Median => T.Exp(Location);

	/// <summary>Gets the mode.</summary>
	public T Mode => T.Exp(T.FusedMultiplyAdd(-Scale, Scale, Location));

	/// <summary>Gets the variance.</summary>
	public T Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>Gets the skewness.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the geometric mean.</summary>
	public T GeometricMean => Median;

	/// <summary>Gets the geometric standard deviation.</summary>
	public T GeometricStandardDeviation => T.Exp(Scale);

	/// <summary>Gets the harmonic mean.</summary>
	public T HarmonicMean => T.Exp(T.FusedMultiplyAdd(-Fractions<T>.Half * Scale, Scale, Location));

	/// <summary>Gets the differential entropy.</summary>
	public T DifferentialEntropy => Location + _logScale + NormalConstants<T>.DifferentialEntropy;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments { get; }

	#endregion

	#region Transformations

	/// <summary>
	/// Transforms a standard normal observation into a log-normal observation.
	/// </summary>
	[Pure]
	internal T TransformNormal(T z)
		=> TransformNormal(Location, Scale, z);

	/// <summary>
	/// Applies an exponential location-scale transformation.
	/// </summary>
	[Pure]
	internal static T TransformNormal(T location, T scale, T z)
		=> T.Exp(T.FusedMultiplyAdd(scale, z, location));

	#endregion

	/// <summary>
	/// Standardizes a logarithmically transformed observation.
	/// </summary>
	[Pure]
	internal T StandardizeLog(T logX)
	{
		var difference = logX - Location;

		if (T.IsInfinity(difference) && T.IsFinite(logX))
			return logX / Scale - Location / Scale;

		return difference / Scale;
	}

	private static T CalculateLogPositiveDifference(T x, T y)
	{
		var difference = x - y;

		if (!T.IsPositiveInfinity(difference))
			return T.Log(difference);

		var half = Fractions<T>.Half;
		var halfDifference = x * half - y * half;

		return T.Log(halfDifference) + Logs<T>.NaturalTwo;
	}

	private static class Constants
	{
		public static readonly T LogSix = T.Log(Numbers<T>.Six);

		public static readonly T LogFifteen = T.Log(Numbers<T>.Fifteen);

		public static readonly T LogSixteen = Numbers<T>.Four * Logs<T>.NaturalTwo;
	}
}
