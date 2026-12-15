using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

/// <summary>Represents the leading nonzero digit in a given radix under Benford’s law.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BenfordDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	IFactorialMoments<TReal>,
	IDiscreteIntervalSupport<TInteger>,
	IMode<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IShannonEntropy<TReal>,
	ILogMomentGeneratingFunction<TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly IModalSet<TInteger> OneModalSet = new SingletonModalSet<TInteger>(TInteger.One);
	
	private readonly UnivariateMoments<double> _moments;
	
	/// <summary>Initializes the default parameters.</summary>
	public BenfordDistribution() : this(10) { }

	/// <summary>Initializes the leading nonzero digit in a given radix under Benford’s law.</summary>
	public BenfordDistribution(int radix)
	{
		MathArgumentException.ThrowIfLessThan(radix, 2);

		Radix = radix;
		Maximum = TInteger.CreateChecked(radix - 1);
		
		_moments = BenfordFunctions.CalculateMoments(radix);
		
		Moments = _moments.ConvertTo<TReal>();
		Support = DiscreteInterval.Closed(Minimum, Maximum);
	}
	
	/// <summary>The base used to represent digits.</summary>
	public int Radix { get; }

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Radix == 2;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum { get; }

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode => TInteger.One;

	/// <summary>The expected value.</summary>
	public TReal Mean => Moments.Mean;

	/// <summary>The second central moment.</summary>
	public TReal Variance => Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public TReal Kurtosis => Moments.Kurtosis;

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => TReal.CreateSaturating(BenfordFunctions.ShannonEntropy(Radix));

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<TReal> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<TInteger> ModalSet => OneModalSet;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (IsDegenerate)
			return TInteger.One;

		return BenfordSampler.Sample<TInteger>(random, Radix);
	}

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 1)
			return Mean;

		return TReal.CreateSaturating(
			BenfordFunctions.RawMoment(Radix, order));
	}

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
		=> TReal.CreateSaturating(BenfordFunctions.LogRawMoment(Radix, order));

	#endregion

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public TReal CentralMoment(int order) 
		=> TReal.CreateSaturating(BenfordFunctions.CentralMoment(Radix, order, _moments));

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public TReal StandardizedMoment(int order) 
		=> TReal.CreateSaturating(BenfordFunctions.StandardizedMoment(Radix, order, _moments));

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		if (order == 1)
			return Mean;

		return TReal.CreateSaturating(BenfordFunctions.FactorialMoment(Radix, order));
	}

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> TReal.CreateSaturating(BenfordFunctions.LogFactorialMoment(Radix, order));

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order) 
		=> TReal.CreateSaturating(BenfordFunctions.Cumulant(Radix, order, _moments));

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(BenfordFunctions.MomentGeneratingFunction(Radix, double.CreateChecked(t)));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(BenfordFunctions.LogMomentGeneratingFunction(Radix, double.CreateChecked(t)));

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z) 
		=> TReal.CreateSaturating(BenfordFunctions.ProbabilityGeneratingFunction(Radix, double.CreateChecked(z)));

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> TReal.CreateSaturating(BenfordFunctions.LogProbabilityGeneratingFunction(Radix, double.CreateChecked(z)));

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Benford Distribution [Radix = {Radix}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is BenfordDistribution<TInteger, TReal> other && Radix == other.Radix;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(typeof(BenfordDistribution<TInteger, TReal>), Radix);

	#endregion
}
