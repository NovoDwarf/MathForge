using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.IdealSoliton;

/// <summary>Represents the ideal soliton degree distribution.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class IdealSolitonDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IRawMoments<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TInteger Two = TInteger.CreateChecked(2);
	
	private static readonly IReadOnlyList<TInteger> FirstMode = Array.AsReadOnly([TInteger.One]);
	private static readonly IReadOnlyList<TInteger> SecondMode = Array.AsReadOnly([Two]);
	private static readonly IReadOnlyList<TInteger> DoubleModes = Array.AsReadOnly([TInteger.One, Two]);
	
	private readonly long _k;
	private readonly UnivariateMoments<double> _moments;
	
	/// <summary>Initializes the default parameters.</summary>
	public IdealSolitonDistribution() : this(TInteger.One) { }

	/// <summary>Initializes the ideal soliton degree distribution.</summary>
	public IdealSolitonDistribution(TInteger k)
	{
		MathArgumentException.ThrowIfNegativeOrZero(k);

		_k = long.CreateChecked(k);

		IdealSolitonFunctions.ValidateK(_k);

		K = k;

		_moments = IdealSolitonFunctions.CalculateMoments(_k);
	}
	
	/// <summary>The maximum degree.</summary>
	public TInteger K { get; }

	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => K == TInteger.One;

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => K <= Two;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum => K;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_moments.Mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_moments.Variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => TReal.CreateSaturating(_moments.Skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => TReal.CreateSaturating(_moments.ExcessKurtosis);

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes => K == TInteger.One ? FirstMode : K == Two ? DoubleModes : SecondMode;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) 
		=> IdealSolitonSampler.Sample(random, K);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(IdealSolitonFunctions.ProbabilityMass(long.CreateChecked(x), _k));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(IdealSolitonFunctions.LogProbabilityMass(long.CreateChecked(x), _k));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(IdealSolitonFunctions.CumulativeDistribution(long.CreateChecked(x), _k));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(IdealSolitonFunctions.LogCumulativeDistribution(long.CreateChecked(x), _k));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		return TInteger.CreateChecked(IdealSolitonFunctions.Quantile(double.CreateChecked(p), _k));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.One;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(IdealSolitonFunctions.SurvivalFunction(long.CreateChecked(x), _k));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(IdealSolitonFunctions.LogSurvivalFunction(long.CreateChecked(x), _k));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		return TReal.CreateSaturating(IdealSolitonFunctions.HazardFunction(long.CreateChecked(x), _k));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order) 
		=> TReal.CreateSaturating(IdealSolitonFunctions.RawMoment(order, _k));

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString() 
		=> $"Ideal Soliton Distribution [K = {K}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is IdealSolitonDistribution<TInteger, TReal> other && K == other.K;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> K.GetHashCode();

	#endregion
}
