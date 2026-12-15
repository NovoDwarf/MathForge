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

/// <summary>Represents the beta distribution on the unit interval.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class BetaDistribution<T> : ContinuousDistribution<T>,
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
	private static readonly T Half = Fractions<T>.Half;
	private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);
	
	private readonly BetaFunctions<T> _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public BetaDistribution() : this(T.One, T.One) { }

	/// <summary>Initializes the beta distribution on the unit interval.</summary>
	public BetaDistribution(T alpha, T beta)
	{
		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		Alpha = alpha;
		Beta = beta;

		_functions = new BetaFunctions<T>(alpha, beta);
		Moments = _functions.Moments.ConvertTo<T>();

		ModalSet = CalculateModalSet();
	}
	
	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }
	
	#region Classification

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => Alpha == T.One && Beta == T.One;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => Alpha == Beta;

	/// <summary>The is arcsin.</summary>
	public bool IsArcsin => Alpha == Half && Beta == Half;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.One;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support => SupportInterval;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => IsSymmetric ? Half : base.Median;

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
		return IsUniform ? random.NextFloatingPoint<T>() : BetaSampler.Sample(random, Alpha, Beta);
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

		if (p == T.Zero || p == T.One || IsUniform)
			return p;

		if (IsSymmetric && p == Half)
			return Half;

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

		if (Alpha < T.One && Beta < T.One)
			return new FiniteModalSet<T>([T.Zero, T.One]);

		if (Alpha <= T.One && Beta >= T.One)
			return new SingletonModalSet<T>(T.Zero);

		if (Beta <= T.One && Alpha >= T.One)
			return new SingletonModalSet<T>(T.One);

		var mode = T.CreateSaturating(_functions.InteriorMode);

		return new SingletonModalSet<T>(mode);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Beta Distribution [Alpha = {Alpha}, Beta = {Beta}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is BetaDistribution<T> other && Alpha.Equals(other.Alpha) && Beta.Equals(other.Beta);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BetaDistribution<T>), Alpha, Beta);

	#endregion
}
