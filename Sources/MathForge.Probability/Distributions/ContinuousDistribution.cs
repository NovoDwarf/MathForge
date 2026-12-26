using System.Numerics;
using MathForge.Abstractions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

/// <summary>Base for continuous scalar laws with density, cumulative probability and quantile operations.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public abstract class ContinuousDistribution<T> : Distribution<T>, IContinuousDistribution<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the quantile at cumulative probability one half.</summary>
	public virtual T Median => Quantile(Fractions<T>.Half);

	/// <summary>Draws an outcome from this distribution using the supplied random stream.</summary>
	/// <param name="random">Random stream from which to draw samples.</param>
	public override T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		return Quantile(random.NextFloatingPoint<T>());
	}
	
	/// <summary>Returns the quantile corresponding to the supplied cumulative probability.</summary>
	/// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
	public abstract T Quantile(T p);

	/// <summary>Evaluates the probability density at the supplied point.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public abstract T ProbabilityDensity(T x);

	/// <summary>Returns the probability of an outcome less than or equal to the argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public abstract T CumulativeDistribution(T x);

	/// <summary>Returns the natural logarithm of the cumulative probability.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public virtual T LogCumulativeDistribution(T x) => T.Log(CumulativeDistribution(x));
	
	/// <summary>Returns the natural logarithm of the density at the supplied point.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public virtual T LogProbabilityDensity(T x) => T.Log(ProbabilityDensity(x));

	/// <summary>Checks the probability argument before evaluating the distribution.</summary>
	/// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
	protected static void ValidateProbability(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));
	}
}