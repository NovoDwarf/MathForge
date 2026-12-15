using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Represents a Poisson distribution.
/// </summary>
/// <typeparam name="TInteger">The discrete outcome type.</typeparam>
/// <typeparam name="TReal">The floating-point type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class PoissonDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	IFactorialMoments<TReal>,
	ICumulants<TReal>,
	IMultipleModes<TInteger>,
	IMode<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;
	
	/// <summary>Initializes the default parameters.</summary>
	public PoissonDistribution() : this(TReal.One) { }

	/// <summary>Initializes a Poisson count with the specified expected value.</summary>
	public PoissonDistribution(TReal lambda)
	{
		MathArgumentException.ThrowIfNotFinite(lambda);
		MathArgumentException.ThrowIfNegative(lambda);

		Lambda = lambda;

		_modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
	}
	
	/// <summary>The rate parameter.</summary>
	public TReal Lambda { get; }

	/// <summary>
	/// Indicates whether the distribution is concentrated at zero.
	/// </summary>
	public bool IsDegenerate => TReal.IsZero(Lambda);

	#region Support

	/// <summary>The lower bound of the distribution support.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <inheritdoc />
	[Pure]
	public bool Contains(TInteger value)
		=> value >= Minimum && (!IsDegenerate || value == Minimum);

	#endregion

	#region Characteristics

	/// <summary>The arithmetic mean.</summary>
	public TReal Mean => Lambda;

	/// <summary>The variance.</summary>
	public TReal Variance => Lambda;

	/// <summary>The standard deviation.</summary>
	public TReal StandardDeviation => TReal.Sqrt(Lambda);

	/// <summary>The skewness.</summary>
	public TReal Skewness => IsDegenerate
		? TReal.NaN
		: TReal.One / StandardDeviation;

	/// <summary>The excess kurtosis.</summary>
	public TReal ExcessKurtosis => IsDegenerate
		? TReal.NaN
		: TReal.One / Lambda;

	/// <summary>The primary mode.</summary>
	public TInteger Mode =>
		TInteger.CreateChecked(TReal.Floor(Lambda));

	/// <summary>All modes of the distribution.</summary>
	public IReadOnlyList<TInteger> Modes => _modes.Value;

	/// <summary>The set of modal values.</summary>
	public IModalSet<TInteger> ModalSet =>
		new FiniteModalSet<TInteger>(Modes);

	/// <summary>The univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments =>
		PoissonFunctions.CalculateMoments(Lambda);

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> PoissonSampler.Sample<TInteger, TReal>(random, Lambda);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> PoissonFunctions.ProbabilityMass(TReal.CreateSaturating(x), Lambda);

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> PoissonFunctions.LogProbabilityMass(TReal.CreateSaturating(x), Lambda);

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> PoissonFunctions.CumulativeDistribution(TReal.CreateSaturating(x), Lambda);

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> PoissonFunctions.LogCumulativeDistribution(TReal.CreateSaturating(x), Lambda);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> PoissonFunctions.Quantile<TInteger, TReal>(p, Lambda);

	#region Reliability

	/// <inheritdoc />
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> PoissonFunctions.SurvivalFunction(TReal.CreateSaturating(x), Lambda);

	/// <inheritdoc />
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> PoissonFunctions.LogSurvivalFunction(TReal.CreateSaturating(x), Lambda);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> TReal.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.NaN;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public TReal RawMoment(int order)
		=> PoissonFunctions.RawMoment(Lambda, order);

	/// <inheritdoc />
	[Pure]
	public TReal CentralMoment(int order)
		=> PoissonFunctions.CentralMoment(Lambda, order);

	/// <inheritdoc />
	[Pure]
	public TReal StandardizedMoment(int order)
		=> PoissonFunctions.StandardizedMoment(Lambda, order);

	#region Factorial Moments

	/// <inheritdoc />
	[Pure]
	public TReal FactorialMoment(int order)
		=> PoissonFunctions.FactorialMoment(Lambda, order);

	/// <summary>Calculates the logarithm of a factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> PoissonFunctions.LogFactorialMoment(Lambda, order);

	#endregion

	/// <inheritdoc />
	[Pure]
	public TReal Cumulant(int order)
		=> PoissonFunctions.Cumulant(Lambda, order);

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> PoissonFunctions.ProbabilityGeneratingFunction(Lambda, z);

	/// <summary>
	/// Calculates the logarithm of the probability generating function.
	/// </summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> PoissonFunctions.LogProbabilityGeneratingFunction(Lambda, z);

	#endregion

	private IReadOnlyList<TInteger> CalculateModes()
	{
		var mode = Mode;

		if (!IsDegenerate && TReal.IsInteger(Lambda))
			return Array.AsReadOnly([mode - TInteger.One, mode]);

		return Array.AsReadOnly([mode]);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Poisson Distribution [Lambda = {Lambda}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is PoissonDistribution<TInteger, TReal> other && Lambda.Equals(other.Lambda);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(PoissonDistribution<TInteger, TReal>), Lambda);

	#endregion
}
