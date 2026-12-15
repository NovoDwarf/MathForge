using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Represents the generalized beta distribution of the first kind.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class GeneralizedBetaFirstKindDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Two = Numbers<T>.Two;
	
	private readonly GeneralizedBetaFirstKindFunctions<T> _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public GeneralizedBetaFirstKindDistribution() : this(Two, Two, T.One, T.One) { }

	/// <summary>Initializes the generalized beta distribution of the first kind.</summary>
	public GeneralizedBetaFirstKindDistribution(T alpha, T beta, T p, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegativeOrZero(p);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Alpha = alpha;
		Beta = beta;
		P = p;
		Scale = scale;

		_functions = new GeneralizedBetaFirstKindFunctions<T>(alpha, beta, p, scale);
		Moments = _functions.Moments.ConvertTo<T>();

		Support = Interval.Closed(T.Zero, Scale);
		ModalSet = CalculateModalSet();
	}
	
	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }

	/// <summary>The positive power parameter.</summary>
	public T P { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }
	
	#region Classification

	/// <summary>Whether the parameters give a beta distribution.</summary>
	public bool IsBeta => P == T.One && Scale == T.One;

	/// <summary>Whether the law reduces to a scaled beta distribution.</summary>
	public bool IsScaledBeta => P == T.One;

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => _functions.IsUniform;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Scale;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => T.CreateSaturating(_functions.Median);

	/// <summary>The second central moment.</summary>
	public T Variance => Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);
		return IsUniform ? Scale * random.NextFloatingPoint<T>() : GeneralizedBetaFirstKindSampler.Sample(random, Alpha, Beta, P, Scale);
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.ProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.LogProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.CumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.LogCumulativeDistribution(x));

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsUniform)
			return Scale * p;

		return T.CreateSaturating(_functions.Quantile(p));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(_functions.SurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> T.CreateSaturating(_functions.LogSurvivalFunction(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.CreateSaturating(_functions.HazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(_functions.LogHazardFunction(x));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> T.CreateSaturating(_functions.RawMoment(order));

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	#endregion

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> T.CreateSaturating(_functions.CentralMoment(order));

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> T.CreateSaturating(_functions.StandardizedMoment(order));

	private IModalSet<T> CalculateModalSet()
	{
		if (IsUniform)
			return new IntervalModalSet<T>(Support);

		return _functions.AlphaP switch
		{
			< 1.0 when Beta < T.One => new FiniteModalSet<T>([Minimum, Maximum]),
			<= 1.0 when Beta >= T.One => new SingletonModalSet<T>(Minimum),
			>= 1.0 when Beta <= T.One => new SingletonModalSet<T>(Maximum),
			_ => new SingletonModalSet<T>(T.CreateSaturating(_functions.InteriorMode))
		};
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Generalized Beta First Kind Distribution [Alpha = {Alpha}, Beta = {Beta}, P = {P}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is GeneralizedBetaFirstKindDistribution<T> other
		   && Alpha.Equals(other.Alpha)
		   && Beta.Equals(other.Beta)
		   && P.Equals(other.P)
		   && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(GeneralizedBetaFirstKindDistribution<T>), Alpha, Beta, P, Scale);

	#endregion
}
