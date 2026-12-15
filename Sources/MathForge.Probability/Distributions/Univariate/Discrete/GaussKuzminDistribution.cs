using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

/// <summary>
/// Represents the discrete Gauss–Kuzmin distribution.
/// </summary>
/// <typeparam name="TInteger">The discrete numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class GaussKuzminDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	IFactorialMoments<TReal>,
	ICumulants<TReal>,
	IMode<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Gets the shared distribution instance.</summary>
	public static GaussKuzminDistribution<TInteger, TReal> Instance { get; }
		= new();

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum;

	#endregion

	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => false;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => false;

	/// <summary>Indicates whether the distribution is uniform.</summary>
	public bool IsUniform => false;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public TReal Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public override TInteger Median => GaussKuzminFunctions.Median<TInteger>();

	/// <summary>Gets the mode.</summary>
	public TInteger Mode => GaussKuzminFunctions.Mode<TInteger>();

	/// <summary>Gets the variance.</summary>
	public TReal Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public TReal StandardDeviation => TReal.NaN;

	/// <summary>Gets the skewness.</summary>
	public TReal Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public TReal Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public TReal ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the first quartile.</summary>
	public TInteger FirstQuartile => TInteger.One;

	/// <summary>Gets the third quartile.</summary>
	public TInteger ThirdQuartile => Numbers<TInteger>.Five;

	/// <summary>Gets the interquartile range.</summary>
	public TInteger InterquartileRange => Numbers<TInteger>.Four;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments => GaussKuzminFunctions.CalculateMoments<TReal>();

	/// <summary>Gets the modal set.</summary>
	public IModalSet<TInteger> ModalSet => Constants.ModalSet;

	#endregion

	#region Sampling

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) => GaussKuzminSampler.Sample<TInteger>(random);

	#endregion

	#region Probability Mass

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

		return GaussKuzminFunctions.LogProbabilityMass(
			TReal.CreateSaturating(x));
	}

	#endregion

	#region Cumulative Distribution

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> -TReal.ExpM1(LogSurvivalFunction(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (!Contains(x))
			return TReal.NegativeInfinity;

		return GaussKuzminFunctions.LogCumulativeDistribution(
			TReal.CreateSaturating(x));
	}

	#endregion

	#region Quantiles

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> GaussKuzminFunctions.Quantile<TInteger, TReal>(p);

	/// <summary>
	/// Calculates the quantile from a survival probability.
	/// </summary>
	[Pure]
	public TInteger QuantileFromSurvival(TReal probability)
		=> GaussKuzminFunctions.QuantileFromSurvival<TInteger, TReal>(
			probability);

	#endregion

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

		return GaussKuzminFunctions.LogSurvivalFunction(
			TReal.CreateSaturating(x));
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

		return GaussKuzminFunctions.LogHazardFunction(
			TReal.CreateSaturating(x));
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

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> GaussKuzminFunctions.RawMoment<TReal>(order);

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
		=> GaussKuzminFunctions.LogRawMoment<TReal>(order);

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> GaussKuzminFunctions.CentralMoment<TReal>(order);

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
		=> GaussKuzminFunctions.StandardizedMoment<TReal>(order);

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> GaussKuzminFunctions.FactorialMoment<TReal>(order);

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> GaussKuzminFunctions.LogFactorialMoment<TReal>(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> GaussKuzminFunctions.Cumulant<TReal>(order);

	#endregion

	#region Equality

	/// <inheritdoc />
	public override string ToString()
		=> "Gauss-Kuzmin Distribution";

	/// <inheritdoc />
	public override bool Equals(object? obj)
		=> obj is GaussKuzminDistribution<TInteger, TReal>;

	/// <inheritdoc />
	public override int GetHashCode()
		=> typeof(GaussKuzminDistribution<TInteger, TReal>).GetHashCode();

	#endregion

	private static class Constants
	{
		public static readonly IModalSet<TInteger> ModalSet = new SingletonModalSet<TInteger>(TInteger.One);
	}
}