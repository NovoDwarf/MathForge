using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Binomial;
using MathForge.Intervals;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete.Binomial;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Represents a beta-binomial distribution.
/// </summary>
/// <typeparam name="TInteger">The discrete numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class BetaBinomialDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	ICumulants<TReal>,
	IFactorialMoments<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IProbabilityGeneratingFunction<TReal>,
	IDiscreteHazardFunction<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly int _trialCount;
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;

	/// <summary>
	/// Initializes a beta-binomial distribution with default parameters.
	/// </summary>
	public BetaBinomialDistribution() : this(Numbers<TInteger>.Ten, TReal.One, TReal.One) { }

	/// <summary>
	/// Initializes a beta-binomial distribution.
	/// </summary>
	public BetaBinomialDistribution(TInteger trials, TReal alpha, TReal beta)
	{
		MathArgumentException.ThrowIfNegative(trials);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		_trialCount = int.CreateChecked(trials);

		Trials = trials;
		Alpha = alpha;
		Beta = beta;

		Moments = BetaBinomialFunctions.CalculateMoments(_trialCount, Alpha, Beta);
		MeanProbability = RatioMath.FractionOfSum(alpha, beta);

		var complementaryProbability = RatioMath.FractionOfSum(beta, alpha);

		ProbabilityVariance = MeanProbability * complementaryProbability * RatioMath.ReciprocalSum(alpha, beta, TReal.One);

		_modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
	}

	#region Parameters

	/// <summary>Gets the number of trials.</summary>
	public TInteger Trials { get; }

	/// <summary>Gets the first beta shape parameter.</summary>
	public TReal Alpha { get; }

	/// <summary>Gets the second beta shape parameter.</summary>
	public TReal Beta { get; }

	/// <summary>Gets the mean of the underlying success probability.</summary>
	public TReal MeanProbability { get; }

	/// <summary>Gets the variance of the underlying success probability.</summary>
	public TReal ProbabilityVariance { get; }

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <summary>Gets the upper support boundary.</summary>
	public TInteger Maximum => Trials;

	/// <summary>Gets the discrete support interval.</summary>
	public DiscreteInterval<TInteger> Support
		=> DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value)
		=> value >= Minimum && value <= Maximum;

	#endregion

	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => TInteger.IsZero(Trials);

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => IsDegenerate || Alpha == Beta;

	/// <summary>Indicates whether the distribution is uniform.</summary>
	public bool IsUniform => IsDegenerate || (Alpha == TReal.One && Beta == TReal.One) || (Trials == TInteger.One && IsSymmetric);

	/// <summary>Indicates whether the distribution is Bernoulli.</summary>
	public bool IsBernoulli => Trials == TInteger.One;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public TReal Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public override TInteger Median
		=> Quantile(Fractions<TReal>.Half);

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

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments { get; }

	/// <summary>Gets the modes of the distribution.</summary>
	public IReadOnlyList<TInteger> Modes => _modes.Value;

	#endregion

	#region Sampling

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> TInteger.CreateChecked(BetaBinomialSampler.Sample(random, _trialCount, Alpha, Beta));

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

		return BetaBinomialFunctions.LogProbabilityMass(_trialCount, int.CreateChecked(x), Alpha, Beta);
	}

	#endregion

	#region Cumulative Distribution

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> TReal.Exp(LogCumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return BetaBinomialFunctions.LogCumulativeDistribution(_trialCount, int.CreateChecked(x), Alpha, Beta);
	}

	#endregion

	#region Quantiles

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (TReal.IsZero(p) || IsDegenerate)
			return Minimum;

		if (p == TReal.One)
			return Maximum;

		return TInteger.CreateChecked(BetaBinomialFunctions.Quantile(_trialCount, Alpha, Beta, p));
	}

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
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return BetaBinomialFunctions.LogSurvivalFunction(_trialCount, int.CreateChecked(x), Alpha, Beta);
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

		if (x == Maximum)
			return TReal.Zero;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return TReal.Min(TReal.Zero, LogProbabilityMass(x) - LogSurvivalFunction(x - TInteger.One));
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x)
		=> -LogSurvivalFunction(x);

	/// <summary>Calculates the logarithmic cumulative hazard function.</summary>
	[Pure]
	public TReal LogCumulativeHazardFunction(TInteger x)
		=> TReal.Log(CumulativeHazardFunction(x));

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.One,
			1 => Mean,
			_ => TReal.Exp(LogRawMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return order switch
		{
			0 => TReal.Zero,
			1 => TReal.Log(Mean),
			_ => MomentMath.LogRawMomentFromLogFactorialMoments<TReal>(LogFactorialMoment, order)
		};
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return TReal.One;
			case 1: return TReal.Zero;
			case 2: return Variance;
		}

		if (IsDegenerate || (IsSymmetric && (order & 1) != 0))
			return TReal.Zero;

		if (order <= 4)
			return MomentMath.CentralMoment(order == 3 ? Skewness : Kurtosis, StandardDeviation, order);
		
		return MomentMath.CentralMomentFromLogRawMoments(LogRawMoment, order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return TReal.One;

		if (!(Variance > TReal.Zero))
			return TReal.NaN;

		switch (order)
		{
			case 1: return TReal.Zero;
			case 2: return TReal.One;
			case 3: return Skewness;
			case 4: return Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return TReal.Zero;

		return MomentMath.LogStandardizedMomentFromLogRawMoments(LogRawMoment, order).ToValue();
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> BetaBinomialFunctions.FactorialMoment(_trialCount, Alpha, Beta, order);

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> BetaBinomialFunctions.LogFactorialMoment(_trialCount, Alpha, Beta, order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		switch (order)
		{
			case 1: return Mean;
			case 2: return Variance;
		}

		if (IsDegenerate || (IsSymmetric && (order & 1) != 0))
			return TReal.Zero;

		return MomentMath.LogScaleCentralMoment(StandardizedCumulant(order), TReal.Log(StandardDeviation), order);
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public TReal StandardizedCumulant(int order)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		if (!(Variance > TReal.Zero))
			return TReal.NaN;

		switch (order)
		{
			case 1: return TReal.Zero;
			case 2: return TReal.One;
			case 3: return Skewness;
			case 4: return ExcessKurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return TReal.Zero;

		return MomentMath.CumulantFromCentralMoments(StandardizedMoment, order);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> BetaBinomialFunctions.ProbabilityGeneratingFunction(_trialCount, Alpha, Beta, z);

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> BetaBinomialFunctions.LogProbabilityGeneratingFunction(_trialCount, Alpha, Beta, z);

	#endregion

	#region Modality

	private IReadOnlyList<TInteger> CalculateModes()
	{
		var modes = BetaBinomialFunctions.GetModes(_trialCount, Alpha, Beta);

		return Array.AsReadOnly(Array.ConvertAll(modes, static x => TInteger.CreateChecked(x)));
	}

	#endregion

	#region Equality

	/// <inheritdoc />
	public override string ToString()
		=> $"Beta-Binomial Distribution [Trials = {Trials}, Alpha = {Alpha}, Beta = {Beta}]";

	/// <inheritdoc />
	public override bool Equals(object? obj)
		=> obj is BetaBinomialDistribution<TInteger, TReal> other
		   && Trials.Equals(other.Trials)
		   && Alpha.Equals(other.Alpha)
		   && Beta.Equals(other.Beta);

	/// <inheritdoc />
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BetaBinomialDistribution<TInteger, TReal>), Trials, Alpha, Beta);

	#endregion
}