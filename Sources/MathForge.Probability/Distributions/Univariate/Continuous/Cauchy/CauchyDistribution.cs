using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Cauchy;

/// <summary>Represents the Cauchy location-scale distribution.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
[UsedImplicitly]
public sealed class CauchyDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IMode<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Four = Numbers<T>.Four;
	private static readonly T LogPi = Maths<T>.LnPi;
	private static readonly T LogFourPi = T.Log(Four * T.Pi);

	private readonly T _logScale;

	/// <summary>Initializes the default parameters.</summary>
	public CauchyDistribution() : this(T.Zero, T.One) { }

	/// <summary>Initializes the Cauchy location-scale distribution.</summary>
	public CauchyDistribution(T location, T scale)
	{
		MathGuard.ThrowIfNotFinite(location);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Location = location;
		Scale = scale;

		_logScale = T.Log(scale);

		ModalSet = new SingletonModalSet<T>(location);
	}

	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Location, T.Zero) && NumericUtils.AreEqual(Scale, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.NegativeInfinity;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.PositiveInfinity;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => T.IsFinite(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => T.NaN;

	/// <inheritdoc />
	public override T Median => Location;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => Location;

	/// <summary>The second central moment.</summary>
	public T Variance => T.NaN;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.NaN;

	/// <summary>The third standardized moment.</summary>
	public T Skewness => T.NaN;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => T.NaN;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => T.NaN;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => LogFourPi + _logScale;

	/// <summary>The 0.25 quantile.</summary>
	public T FirstQuartile => Location - Scale;

	/// <summary>The 0.75 quantile.</summary>
	public T ThirdQuartile => Location + Scale;

	/// <summary>The difference between the third and first quartiles.</summary>
	public T InterquartileRange => Two * Scale;

	/// <summary>The median distance from the median.</summary>
	public T MedianAbsoluteDeviation => Scale;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => UnivariateMoments<T>.Undefined;

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> CauchySampler.Sample(random, Location, Scale);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return T.NegativeInfinity;

		var logAbsoluteZ = LogAbsoluteStandardized(x);

		return -LogPi - _logScale - StandardCauchyFunctions.LogQuadraticTerm(logAbsoluteZ);
	}

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsNegativeInfinity(x))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		if (NumericUtils.AreEqual(x, Location))
			return -T.Log(Two);

		var logTail = CalculateLogTail(x);

		return NumericUtils.LessThan(x, Location) ? logTail : LogMath.LogOneMinusExp(logTail);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);
		return StandardCauchyFunctions.Quantile(p, Location, Scale);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsNegativeInfinity(x))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, Location))
			return -T.Log(Two);

		var logTail = CalculateLogTail(x);

		return NumericUtils.GreaterThan(x, Location) ? logTail : LogMath.LogOneMinusExp(logTail);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsInfinity(x))
			return T.NegativeInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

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

	#region Numerical Helpers

	private T CalculateLogTail(T x)
		=> StandardCauchyFunctions.LogTail(LogAbsoluteStandardized(x));

	private T LogAbsoluteStandardized(T x)
	{
		var difference = T.Abs(x - Location);

		if (T.IsPositiveInfinity(difference) && T.IsFinite(x))
		{
			var halfDifference = T.Abs(Half * x - Half * Location);

			return T.Log(halfDifference) + T.Log(Two) - _logScale;
		}

		if (NumericUtils.AreEqual(difference, T.Zero))
			return T.NegativeInfinity;

		var standardized = difference / Scale;

		if (T.IsFinite(standardized) && NumericUtils.GreaterThanOrEqual(standardized, T.BitIncrement(T.Zero)) && T.IsNormal(standardized))
			return T.Log(standardized);

		return T.Log(difference) - _logScale;
	}

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Cauchy Distribution [Location = {Location}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is CauchyDistribution<T> other && Location.Equals(other.Location) && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(CauchyDistribution<T>), Location, Scale);

	#endregion
}
