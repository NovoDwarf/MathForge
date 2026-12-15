using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Represents the Balding–Nichols law parameterized by frequency and population differentiation.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class BaldingNicholsDistribution<T> : ContinuousDistribution<T>,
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
	private static readonly Interval<T> SupportInterval = Interval.Closed(T.Zero, T.One);
	private readonly BetaDistribution<T> _distribution;
	
	/// <summary>Initializes the default parameters.</summary>
	public BaldingNicholsDistribution() : this(Fractions<T>.Half, T.CreateChecked(0.1)) { }

	/// <summary>Initializes the Balding–Nichols law parameterized by frequency and population differentiation.</summary>
	public BaldingNicholsDistribution(T p, T fst)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotFinite(fst);

		MathArgumentException.ThrowIfNotInRange(p, Interval.Open(T.Zero, T.One));
		MathArgumentException.ThrowIfNotInRange(fst, Interval.Open(T.Zero, T.One));

		P = p;
		Fst = fst;

		var concentration = (T.One - fst) / fst;

		Alpha = p * concentration;
		Beta = (T.One - p) * concentration;

		_distribution = new BetaDistribution<T>(Alpha, Beta);
	}
	
	#region Parameters

	/// <summary>The mean allele frequency.</summary>
	public T P { get; }

	/// <summary>The population differentiation coefficient.</summary>
	public T Fst { get; }

	/// <summary>The first shape parameter.</summary>
	public T Alpha { get; }

	/// <summary>The second shape parameter.</summary>
	public T Beta { get; }

	/// <summary>The concentration.</summary>
	public T Concentration => (T.One - Fst) / Fst;

	#endregion

	#region Classification

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => _distribution.IsUniform;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => P == Fractions<T>.Half;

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
	public T Mean => P;

	/// <inheritdoc />
	public override T Median => _distribution.Median;

	/// <summary>The second central moment.</summary>
	public T Variance => P * (T.One - P) * Fst;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(P) * T.Sqrt(T.One - P) * T.Sqrt(Fst);

	/// <summary>The third standardized moment.</summary>
	public T Skewness => _distribution.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => _distribution.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => _distribution.Kurtosis;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _distribution.DifferentialEntropy;

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet => _distribution.ModalSet;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> _distribution.Sample(random);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> _distribution.ProbabilityDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> _distribution.LogProbabilityDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> _distribution.CumulativeDistribution(x);

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> _distribution.LogCumulativeDistribution(x);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
		=> _distribution.Quantile(p);

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> _distribution.SurvivalFunction(x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> _distribution.LogSurvivalFunction(x);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> _distribution.HazardFunction(x);

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> _distribution.LogHazardFunction(x);

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> _distribution.CumulativeHazardFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> _distribution.RawMoment(order);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> _distribution.CentralMoment(order);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _distribution.StandardizedMoment(order);

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Balding-Nichols Distribution [P = {P}, Fst = {Fst}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is BaldingNicholsDistribution<T> other && P.Equals(other.P) && Fst.Equals(other.Fst);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BaldingNicholsDistribution<T>), P, Fst);

	#endregion
}
