using System.Numerics;

namespace MathForge.Characteristics.Reliability;

/// <summary>Describes conditional event probabilities at discrete outcomes.</summary>
/// <typeparam name="TInteger">Integer representation of discrete values.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public interface IDiscreteHazardFunction<TInteger, TReal> : ISurvivalFunction<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Returns the conditional probability of an event at this outcome given survival up to it.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal HazardFunction(TInteger x);

	/// <summary>Evaluates the natural logarithm of the hazard.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal LogHazardFunction(TInteger x) => TReal.Log(HazardFunction(x));

	/// <summary>Evaluates the accumulated hazard up to the supplied argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal CumulativeHazardFunction(TInteger x) => -LogSurvivalFunction(x);
}