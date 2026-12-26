using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Panjer;

/// <summary>Represents a counting law selected by the Panjer recurrence coefficients.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete")]
public sealed class PanjerDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMode<TInteger>,
	IMultipleModes<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ICumulants<TReal>,
	ISupport<TInteger>
	where TInteger : struct, IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal Four = Numbers<TReal>.Four;

	private readonly PanjerFunctions<TInteger, TReal> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public PanjerDistribution() : this(TReal.Zero, TReal.One) { }

	/// <summary>Initializes a counting law selected by the Panjer recurrence coefficients.</summary>
	public PanjerDistribution(TReal a, TReal b)
	{
		MathGuard.ThrowIfNotFinite(a);
		MathGuard.ThrowIfGreaterThanOrEqual(a, TReal.One);

		MathGuard.ThrowIfNotFinite(b);

		A = a;
		B = b;

		var sum = a + b;

		MathGuard.ThrowIfNotNonNegativeFinite(sum, MathGuardExceptionKind.Argument, nameof(b), "A + B must be finite and non-negative.");

		_functions = new PanjerFunctions<TInteger, TReal>(a, b, sum);

		(UnderlyingDistribution, Family, Maximum) = CreateDistribution(a, b);
	}

	/// <summary>The constant term in the ratio of successive masses.</summary>
	public TReal A { get; }

	/// <summary>The coefficient of the reciprocal count in the mass ratio.</summary>
	public TReal B { get; }

	/// <summary>The law selected by the recurrence parameters.</summary>
	public PanjerFamily Family { get; }

	/// <summary>The distribution implementing the selected Panjer family.</summary>
	public DiscreteDistribution<TInteger, TReal> UnderlyingDistribution { get; }

	/// <summary>The probability mass at zero.</summary>
	public TReal ProbabilityZero => _functions.ProbabilityZero;

	/// <summary>The natural logarithm of the mass at zero.</summary>
	public TReal LogProbabilityZero => _functions.LogProbabilityZero;

	private IDiscreteHazardFunction<TInteger, TReal> Reliability
		=> (IDiscreteHazardFunction<TInteger, TReal>)UnderlyingDistribution;

	#region Classification

	/// <summary>Whether the support has finite bounds.</summary>
	public bool IsBounded => Maximum != null;

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Family == PanjerFamily.Degenerate;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && (Maximum is not { } maximum || value <= maximum);

	/// <summary>The upper support bound.</summary>
	public TInteger? Maximum { get; }

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => _functions.Mean;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _functions.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => _functions.StandardDeviation;

	/// <inheritdoc />
	public override TInteger Median => UnderlyingDistribution.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode
	{
		get
		{
			if (UnderlyingDistribution is IMode<TInteger> modal)
				return modal.Mode;

			return Modes[0];
		}
	}

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes =>
		UnderlyingDistribution switch
		{
			IMultipleModes<TInteger> multiple => multiple.Modes,
			IMode<TInteger> single => Array.AsReadOnly([single.Mode]),
			_ => throw new NotSupportedException("The underlying distribution does not expose modes.")
		};

	/// <summary>The set of modes.</summary>
	public IModalSet<TInteger> ModalSet => ((IModalDistribution<TInteger>)UnderlyingDistribution).ModalSet;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _functions.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _functions.ExcessKurtosis;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		return UnderlyingDistribution.Sample(random);
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> UnderlyingDistribution.ProbabilityMass(x);

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> UnderlyingDistribution.LogProbabilityMass(x);

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> UnderlyingDistribution.CumulativeDistribution(x);

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> UnderlyingDistribution.LogCumulativeDistribution(x);

	/// <summary>Returns the ratio of a mass to its predecessor.</summary>
	[Pure]
	public TReal RecurrenceFactor(TInteger k) => _functions.RecurrenceFactor(k, Maximum);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);
		return UnderlyingDistribution.Quantile(p);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> Reliability.SurvivalFunction(x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> Reliability.LogSurvivalFunction(x);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> Reliability.HazardFunction(x);

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
		=> Reliability.LogHazardFunction(x);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order) => _functions.Cumulant(order);

	private static (DiscreteDistribution<TInteger, TReal> Distribution, PanjerFamily Family, TInteger? Maximum) CreateDistribution(TReal a, TReal b)
	{
		var sum = a + b;

		if (NumericUtils.AreEqual(sum, TReal.Zero))
			return (new PoissonDistribution<TInteger, TReal>(TReal.Zero), PanjerFamily.Degenerate, TInteger.Zero);

		if (NumericUtils.AreEqual(a, TReal.Zero))
			return (new PoissonDistribution<TInteger, TReal>(b), PanjerFamily.Poisson, null);

		if (NumericUtils.GreaterThan(a, TReal.Zero))
		{
			var shape = sum / a;
			var probability = TReal.One - a;

			MathGuard.ThrowIfNotPositiveFinite(shape, MathGuardExceptionKind.Argument, nameof(b), "Negative binomial parameters cannot be represented.");
			MathGuard.ThrowIfGreaterThanOrEqual(probability, TReal.One, MathGuardExceptionKind.Argument, nameof(b), "Negative binomial parameters cannot be represented.");

			return (new NegativeBinomialDistribution<TInteger, TReal>(shape, probability), PanjerFamily.NegativeBinomial, null);
		}

		var trials = -sum / a;
		var roundedTrials = TReal.Round(trials);

		var tolerance = Four * TReal.Abs(TReal.BitIncrement(trials) - trials);

		MathGuard.ThrowIfNotFinite(trials, MathGuardExceptionKind.Argument, nameof(b), "Negative A requires a non-negative integer trial count.");
		MathGuard.ThrowIfLessThan(roundedTrials, TReal.One, MathGuardExceptionKind.Argument, nameof(b), "Negative A requires a non-negative integer trial count.");
		MathGuard.ThrowIfGreaterThan(TReal.Abs(trials - roundedTrials), tolerance, MathGuardExceptionKind.Argument, nameof(b), "Negative A requires a non-negative integer trial count.");

		var n = TInteger.CreateChecked(roundedTrials);
		var p = -a / (TReal.One - a);

		MathGuard.ThrowIfNegativeOrZero(p, MathGuardExceptionKind.Argument, nameof(a), "Binomial probability cannot be represented.");
		MathGuard.ThrowIfGreaterThanOrEqual(p, TReal.One, MathGuardExceptionKind.Argument, nameof(a), "Binomial probability cannot be represented.");

		return (new BinomialDistribution<TInteger, TReal>(n, p), PanjerFamily.Binomial, n);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Panjer Distribution [A = {A}, B = {B}, Family = {Family}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is PanjerDistribution<TInteger, TReal> other && A.Equals(other.A) && B.Equals(other.B);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(PanjerDistribution<TInteger, TReal>), A, B);

	#endregion
}
