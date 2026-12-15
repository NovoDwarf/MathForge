using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerical.SpecialFunctions.Harmonic;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Represents a finite power law on ranks starting at one.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class ZipfDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IDiscreteIntervalSupport<TInteger>,
	IMode<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	IShannonEntropy<TReal>,
	IRawMoments<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly long _n;
	private readonly double _s;
	private readonly double _normalization;
	private readonly double _logNormalization;

	private readonly Lazy<UnivariateMoments<double>> _moments;
	private readonly Lazy<double> _entropy;
	private readonly ZipfSampler _sampler;

	/// <summary>Initializes the default parameters.</summary>
	public ZipfDistribution() : this(TInteger.CreateChecked(10), TReal.One) { }

	/// <summary>Initializes a finite power law on ranks starting at one.</summary>
	public ZipfDistribution(TInteger n, TReal s)
	{
		MathArgumentException.ThrowIfNegativeOrZero(n);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNegativeOrZero(s);

		_n = long.CreateChecked(n);
		_s = double.CreateChecked(s);

		MathArgumentException.ThrowIfGreaterThan(_n, Floats.SingleMaxSafeInteger, nameof(n), "N exceeds the numerical backend limit.");

		N = n;
		S = s;

		_normalization = GeneralizedHarmonicNumber.Calculate(_n, _s);
		_logNormalization = Math.Log(_normalization);
		_moments = new Lazy<UnivariateMoments<double>>(() => ZipfFunctions.CalculateMoments(_n, _s, _normalization));
		_entropy = new Lazy<double>(() => ZipfFunctions.Entropy(_n, _s, _normalization));
		_sampler = new ZipfSampler(_n, _s);
	}
	
	/// <summary>The largest rank.</summary>
	public TInteger N { get; }

	/// <summary>The power law exponent.</summary>
	public TReal S { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public TReal LogNormalization => TReal.CreateSaturating(_logNormalization);
	
	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => N == TInteger.One;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum => N;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode => TInteger.One;

	/// <summary>The normalizing factor.</summary>
	public TReal Normalization => TReal.CreateSaturating(_normalization);

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_moments.Value.Mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_moments.Value.Variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Value.Variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => TReal.CreateSaturating(_moments.Value.Skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => TReal.CreateSaturating(_moments.Value.ExcessKurtosis);

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => TReal.CreateSaturating(_entropy.Value);

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) 
		=> TInteger.CreateChecked(_sampler.Sample(random));

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> TReal.Exp(LogProbabilityMass(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(ZipfFunctions.LogProbabilityMass(long.CreateChecked(x), _n, _s, _logNormalization));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(ZipfFunctions.CumulativeDistribution(long.CreateChecked(x), _n, _s, _normalization));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(ZipfFunctions.LogCumulativeDistribution(long.CreateChecked(x), _n, _s, _normalization));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);
		return TInteger.CreateChecked(ZipfFunctions.Quantile(double.CreateChecked(p), _n, _s, _normalization));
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

		return TReal.CreateSaturating(ZipfFunctions.SurvivalFunction(long.CreateChecked(x), _n, _s, _normalization));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(ZipfFunctions.LogSurvivalFunction(long.CreateChecked(x), _n, _s, _normalization));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		if (x == Maximum)
			return TReal.One;

		return TReal.CreateSaturating(ZipfFunctions.HazardFunction(long.CreateChecked(x), _n, _s));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> TReal.CreateSaturating(ZipfFunctions.RawMoment(order, _n, _s, _normalization));

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
	{
		MathArgumentException.ThrowIfNotProbability(z);
		return TReal.CreateSaturating(ZipfFunctions.ProbabilityGeneratingFunction(double.CreateChecked(z), _n, _s, _normalization));
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Zipf Distribution [N = {N}, S = {S}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ZipfDistribution<TInteger, TReal> other && N == other.N && S == other.S;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(N, S);

	#endregion
}
