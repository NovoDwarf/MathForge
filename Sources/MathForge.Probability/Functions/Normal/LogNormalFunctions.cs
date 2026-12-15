using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Normal;

/// <summary>
/// Provides probability, reliability and moment functions
/// for the log-normal distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
public sealed class LogNormalFunctions<T> where T : IFloatingPointIeee754<T>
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
		MathArgumentException.ThrowIfNotFinite(location);
		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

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

	#region Properties

	/// <summary>Gets the location parameter.</summary>
	public T Location { get; }

	/// <summary>Gets the scale parameter.</summary>
	public T Scale { get; }

	/// <summary>Gets the lower bound of the support.</summary>
	public T Minimum => T.Zero;

	/// <summary>Gets the upper bound of the support.</summary>
	public T Maximum => T.PositiveInfinity;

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

	/// <summary>Indicates whether the underlying normal distribution is standard.</summary>
	public bool IsStandard => T.IsZero(Location) && Scale == T.One;

	#endregion

	#region Probability Functions

	/// <summary>Calculates the quantile.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return T.Zero;

		if (p == T.One)
			return T.PositiveInfinity;

		if (p == Fractions<T>.Half)
			return Median;

		return TransformNormal(
			StandardNormalFunctions.Quantile(p));
	}

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logX = T.Log(x);
		var z = StandardizeLog(logX);

		return StandardNormalFunctions.LogProbabilityDensity(z) - logX - _logScale;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.One;

		return StandardNormalFunctions.CumulativeDistribution(StandardizeLog(T.Log(x)));
	}

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		return StandardNormalFunctions.LogCumulativeDistribution(StandardizeLog(T.Log(x)));
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.One;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		return StandardNormalFunctions.SurvivalFunction(StandardizeLog(T.Log(x)));
	}

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero)
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		return StandardNormalFunctions.LogSurvivalFunction(StandardizeLog(T.Log(x)));
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= T.Zero || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logX = T.Log(x);
		var z = StandardizeLog(logX);

		if (!T.IsPositiveInfinity(z))
			return StandardNormalFunctions.LogHazardFunction(z) - logX - _logScale;
	
		var logDifference = CalculateLogPositiveDifference(logX, Location);

		return logDifference - Numbers<T>.Two * _logScale - logX;
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => Mean,
			_ => T.Exp(CalculateLogRawMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => _logMean,
			_ => CalculateLogRawMoment(order)
		};
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			1 => T.Zero,
			2 => Variance,
			_ => T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.Zero,
			1 => T.NegativeInfinity,
			2 => _logVariance,
			_ => MomentMath.ScaleLogMoment(LogStandardizedMoment(order), _logStandardDeviation, order)
		};
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 or 2 => T.One,
			1 => T.Zero,
			3 => Skewness,
			4 => Kurtosis,
			_ => T.Exp(LogStandardizedMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		switch (order)
		{
			case 0:
			case 2: return T.Zero;
			case 1: return T.NegativeInfinity;
			case 3: return CalculateLogSkewness();
			case 4: return LogMath.LogAddExp(Logs<T>.NaturalThree, CalculateLogExcessKurtosis());
		}

		var cumulants = CalculateLogStandardizedCumulants(order);

		return MomentMath.LogCentralMomentFromLogCumulants<T>(cumulants, order);
	}

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Exp(LogCumulant(order))
		};
	}

	/// <summary>Calculates a logarithmic cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => _logMean,
			2 => _logVariance,
			_ => MomentMath.ScaleLogMoment(LogStandardizedCumulant(order), _logStandardDeviation, order)
		};
	}

	/// <summary>Calculates a standardized cumulant.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			3 => Skewness,
			4 => ExcessKurtosis,
			_ => T.Exp(LogStandardizedCumulant(order))
		};
	}

	/// <summary>Calculates a logarithmic standardized cumulant.</summary>
	[Pure]
	public T LogStandardizedCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => T.NegativeInfinity,
			2 => T.Zero,
			3 => CalculateLogSkewness(),
			4 => CalculateLogExcessKurtosis(),
			_ => CalculateLogStandardizedCumulants(order)[order]
		};
	}

	#endregion

	#region Moment Calculations

	private UnivariateMoments<T> CalculateMoments()
	{
		return new UnivariateMoments<T>(
			T.Exp(_logMean),
			T.Exp(_logVariance),
			T.Exp(CalculateLogSkewness()),
			T.Exp(CalculateLogExcessKurtosis()));
	}

	private T CalculateLogRawMoment(int order)
	{
		if (order == 0)
			return T.Zero;

		// E[X^r] = exp(r * mu + r² * sigma² / 2).

		var n = T.CreateChecked(order);
		var half = Fractions<T>.Half;

		var halfOrderScale = (half * n) * Scale;

		if (T.IsPositiveInfinity(halfOrderScale * Scale))
		{
			var halfInner = T.FusedMultiplyAdd(Fractions<T>.Quarter * n * Scale, Scale, half * Location);
			return (n * halfInner) * Numbers<T>.Two;
		}

		var inner = T.FusedMultiplyAdd(halfOrderScale, Scale, Location);
		return n * inner;
	}

	private T CalculateLogSkewness() 
		=> T.FusedMultiplyAdd(Fractions<T>.Half, _logRelativeVariance, LogMath.LogAddExp(_logRelativeVariance, Logs<T>.NaturalThree));

	private T CalculateLogExcessKurtosis()
	{
		// Excess kurtosis = 16v + 15v² + 6v³ + v⁴.

		var logV = _logRelativeVariance;
		var result = LogMath.LogAddExp(Constants.LogSixteen + logV, T.FusedMultiplyAdd(Numbers<T>.Two, logV, Constants.LogFifteen));

		result = LogMath.LogAddExp(result, T.FusedMultiplyAdd(Numbers<T>.Three, logV, Constants.LogSix));

		return LogMath.LogAddExp(result, Numbers<T>.Four * logV);
	}

	#endregion

	#region Cumulant Calculations

	/// <summary>
	/// Calculates logarithmic standardized cumulants
	/// using connected weighted graphs.
	/// </summary>
	/// <remarks>
	/// The algorithm requires O(n²) time and O(n) auxiliary memory.
	/// </remarks>
	private T[] CalculateLogStandardizedCumulants(int order)
	{
		var length = checked(order + 1);
		var cumulants = new T[length];

		Array.Fill(cumulants, T.NegativeInfinity);

		if (order < 2)
			return cumulants;

		cumulants[2] = T.Zero;

		if (order < 3)
			return cumulants;

		cumulants[3] = CalculateLogSkewness();

		if (order < 4)
			return cumulants;

		cumulants[4] = CalculateLogExcessKurtosis();

		if (order == 4)
			return cumulants;

		if (T.IsPositiveInfinity(_scaleSquared))
		{
			Array.Fill(cumulants, T.PositiveInfinity, 5, order - 4);
			return cumulants;
		}

		// partitions[m] corresponds to the normalized
		// connected graph polynomial of order m + 1.

		var partitions = new T[order];
		var attachments = new T[order];

		partitions[0] = T.Zero;

		for (var k = 1; k < order; k++)
			attachments[k] = CalculateLogAttachmentFactor(k);

		for (var m = 1; m < order; m++)
		{
			var result = T.NegativeInfinity;
			var logCoefficient = T.Zero;

			for (var k = 1; k <= m; k++)
			{
				var term = logCoefficient + partitions[k - 1] + attachments[k] + partitions[m - k];

				result = LogMath.LogAddExp(result, term);

				if (k < m)
					logCoefficient += LogMath.LogRatio(T.CreateChecked(m - k), T.CreateChecked(k));
			}

			partitions[m] = result;

			var n = m + 1;

			if (n < 5)
				continue;

			var exponent = T.FusedMultiplyAdd(Fractions<T>.Half, T.CreateChecked(n), -T.One);

			cumulants[n] = T.FusedMultiplyAdd(exponent, _logRelativeVariance, result);
		}

		return cumulants;
	}

	private T CalculateLogAttachmentFactor(int size)
	{
		// ((1 + v)^size - 1) / v
		// = expm1(size * sigma²) / expm1(sigma²).

		if (size == 1)
			return T.Zero;

		var n = T.CreateChecked(size);

		if (T.IsZero(_scaleSquared))
			return T.Log(n);

		var exponent = n * _scaleSquared;

		return LogMath.LogExpM1(exponent) - _logRelativeVariance;
	}

	#endregion

	#region Numerical Functions

	private T CalculateLogRelativeVariance()
	{
		// Recover the logarithmic variance when sigma²
		// underflows to zero.

		if (T.IsZero(_scaleSquared))
			return Numbers<T>.Two * _logScale;

		return LogMath.LogExpM1(_scaleSquared);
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

	#endregion

	#region Transformations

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

	private static class Constants
	{
		public static readonly T LogSix = T.Log(Numbers<T>.Six);

		public static readonly T LogFifteen = T.Log(Numbers<T>.Fifteen);

		public static readonly T LogSixteen = Numbers<T>.Four * Logs<T>.NaturalTwo;
	}
}