using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Logarithmic;

/// <summary>
/// Represents a discrete logarithmic series distribution.
/// </summary>
/// <typeparam name="TInteger">The integer numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed partial class LogarithmicDistribution<TInteger, TReal>
	: DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	IFactorialMoments<TReal>,
	ICumulants<TReal>,
	IMode<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IProbabilityGeneratingFunction<TReal>,
	ILogMomentGeneratingFunction<TReal>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Initializes a logarithmic distribution with default parameters.</summary>
	public LogarithmicDistribution() : this(Fractions<TReal>.Half) { }

	/// <summary>Initializes a logarithmic distribution.</summary>
	/// <param name="p">The distribution parameter in the open unit interval.</param>
	public LogarithmicDistribution(TReal p)
	{
		Moments = LogarithmicFunctions.CalculateMoments(p);

		P = p;
		Q = TReal.One - p;
	}
	
	/// <summary>Gets the distribution parameter.</summary>
	public TReal P { get; }

	/// <summary>Gets the complementary parameter.</summary>
	public TReal Q { get; }
	
	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => false;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => false;

	/// <summary>Indicates whether the distribution is uniform.</summary>
	public bool IsUniform => false;

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value)
		=> value >= Minimum;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public TReal Mean => Moments.Mean;

	/// <summary>Gets the median of the distribution.</summary>
	public override TInteger Median => Quantile(Fractions<TReal>.Half);

	/// <summary>Gets the mode of the distribution.</summary>
	public TInteger Mode
		=> LogarithmicFunctions.Mode<TInteger>();

	/// <summary>Gets the variance.</summary>
	public TReal Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public TReal StandardDeviation => Moments.StandardDeviation;

	/// <summary>Gets the skewness.</summary>
	public TReal Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public TReal Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public TReal ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the coefficient of variation.</summary>
	public TReal CoefficientOfVariation => StandardDeviation / Mean;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments { get; }

	/// <summary>Gets the modal set.</summary>
	public IModalSet<TInteger> ModalSet => Constants.ModalSet;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> LogarithmicSampler.Sample<TInteger, TReal>(random, P);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> TReal.Exp(LogProbabilityMass(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (!Contains(x))
			return TReal.NegativeInfinity;

		return LogarithmicFunctions.LogProbabilityMass(TReal.CreateSaturating(x), P);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> TReal.Exp(LogCumulativeDistribution(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (!Contains(x))
			return TReal.NegativeInfinity;

		return LogarithmicFunctions.LogCumulativeDistribution(TReal.CreateSaturating(x), P);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> LogarithmicFunctions.Quantile<TInteger, TReal>(p, P);

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> TReal.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.Zero;

		return LogarithmicFunctions.LogSurvivalFunction(TReal.CreateSaturating(x), P);
	}

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> TReal.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.NaN;

		return LogarithmicFunctions.LogHazardFunction(TReal.CreateSaturating(x), P);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x)
		=> -LogSurvivalFunction(x);

	/// <summary>
	/// Calculates the logarithmic cumulative hazard function.
	/// </summary>
	[Pure]
	public TReal LogCumulativeHazardFunction(TInteger x)
		=> TReal.Log(CumulativeHazardFunction(x));

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Logarithmic Distribution [P = {P}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is LogarithmicDistribution<TInteger, TReal> other
		   && P.Equals(other.P);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(LogarithmicDistribution<TInteger, TReal>), P);

	#endregion

	private static class Constants
	{
		public static readonly IModalSet<TInteger> ModalSet = new SingletonModalSet<TInteger>(TInteger.One);
	}
}
