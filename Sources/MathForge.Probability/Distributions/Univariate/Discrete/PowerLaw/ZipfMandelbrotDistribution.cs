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
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Represents a finite power law on shifted positive ranks.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class ZipfMandelbrotDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IDiscreteIntervalSupport<TInteger>,
	IMode<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	IShannonEntropy<TReal>,
	IRawMoments<TReal>,
	ILogMomentGeneratingFunction<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly ZipfMandelbrotFunctions _functions;
	private readonly ZipfMandelbrotSampler _sampler;

	/// <summary>Initializes the default parameters.</summary>
	public ZipfMandelbrotDistribution() : this(TInteger.CreateChecked(10), TReal.One, TReal.Zero) { }

	/// <summary>Initializes a finite power law on shifted positive ranks.</summary>
	public ZipfMandelbrotDistribution(TInteger n, TReal s, TReal q)
	{
		MathArgumentException.ThrowIfLessThanOrEqual(n, TInteger.Zero);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNegativeOrZero(s);

		MathArgumentException.ThrowIfNotFinite(q);
		MathArgumentException.ThrowIfLessThanOrEqual(q, -TReal.One);

		N = n;
		S = s;
		Q = q;

		_functions = new ZipfMandelbrotFunctions(int.CreateChecked(n), double.CreateChecked(s), double.CreateChecked(q));
		_sampler = new ZipfMandelbrotSampler(_functions);
	}
	
	/// <summary>The largest rank.</summary>
	public TInteger N { get; }

	/// <summary>The power law exponent.</summary>
	public TReal S { get; }

	/// <summary>The shift applied to each rank.</summary>
	public TReal Q { get; }

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public TReal LogNormalization => TReal.CreateSaturating(_functions.LogNormalization);
	
	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => N == TInteger.One;

	/// <summary>Whether the rank shift is zero.</summary>
	public bool IsZipf => Q == TReal.Zero;

	#endregion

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
	public TReal Normalization =>
		TReal.CreateSaturating(Math.Exp(_functions.LogNormalization));

	/// <summary>The expected value.</summary>
	public TReal Mean =>
		TReal.CreateSaturating(_functions.Moments.Mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance =>
		TReal.CreateSaturating(_functions.Moments.Variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation =>
		TReal.CreateSaturating(Math.Sqrt(_functions.Moments.Variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness =>
		TReal.CreateSaturating(_functions.Moments.Skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis =>
		TReal.CreateSaturating(_functions.Moments.ExcessKurtosis);

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy =>
		TReal.CreateSaturating(_functions.Entropy);

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) 
		=> _sampler.Sample<TInteger>(random);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_functions.ProbabilityMass(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(_functions.LogProbabilityMass(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(_functions.CumulativeDistribution(int.CreateChecked(x)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(_functions.LogCumulativeDistribution(int.CreateChecked(x)));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		return TInteger.CreateChecked(_functions.Quantile(double.CreateChecked(p)));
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

		return TReal.CreateSaturating(_functions.SurvivalFunction(int.CreateChecked(x)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(_functions.LogSurvivalFunction(int.CreateChecked(x)));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NaN;

		return TReal.CreateSaturating(_functions.HazardFunction(int.CreateChecked(x)));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order) 
		=> TReal.CreateSaturating(_functions.RawMoment(order));

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z) 
		=> TReal.CreateSaturating(_functions.ProbabilityGeneratingFunction(double.CreateChecked(z)));

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(_functions.MomentGeneratingFunction(double.CreateChecked(t)));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(_functions.LogMomentGeneratingFunction(double.CreateChecked(t)));

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Zipf-Mandelbrot Distribution [N = {N}, S = {S}, Q = {Q}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ZipfMandelbrotDistribution<TInteger, TReal> other && N == other.N && S == other.S && Q == other.Q;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(N, S, Q);

	#endregion
}
