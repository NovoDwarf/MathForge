using System.Numerics;
using MathForge.Abstractions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

/// <summary>Base for discrete scalar laws with probability masses and cumulative probabilities.</summary>
/// <typeparam name="TInteger">Integer representation of discrete values.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public abstract class DiscreteDistribution<TInteger, TReal> : Distribution<TInteger>, IDiscreteUnivariateDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Gets the quantile at cumulative probability one half.</summary>
	public virtual TInteger Median => Quantile(Fractions<TReal>.Half);

	/// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
	/// <param name="random">Random stream from which to draw samples.</param>
	public override TInteger Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		return Quantile(random.NextFloatingPoint<TReal>());
	}

	/// <summary>Returns the quantile corresponding to the supplied cumulative probability.</summary>
	/// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
	public abstract TInteger Quantile(TReal p);

	/// <summary>Returns the probability assigned to exactly the supplied outcome.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public abstract TReal ProbabilityMass(TInteger x);

	/// <summary>Returns the natural logarithm of the point mass, or negative infinity for zero mass.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public virtual TReal LogProbabilityMass(TInteger x) => TReal.Log(ProbabilityMass(x));

	/// <summary>Returns the probability of an outcome less than or equal to the argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public abstract TReal CumulativeDistribution(TInteger x);

	/// <summary>Returns the natural logarithm of the cumulative probability.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public virtual TReal LogCumulativeDistribution(TInteger x) => TReal.Log(CumulativeDistribution(x));
	
	/// <summary>Checks the probability argument before evaluating the distribution.</summary>
	/// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
	protected static void ValidateProbability(TReal p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, Interval.Closed(TReal.Zero, TReal.One));
	}
}