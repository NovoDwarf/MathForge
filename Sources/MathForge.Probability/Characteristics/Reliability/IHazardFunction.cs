using System.Numerics;

namespace MathForge.Characteristics.Reliability;

/// <summary>Describes the instantaneous event rate and its cumulative form.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IHazardFunction<T> : ISurvivalFunction<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the event rate conditional on survival to the argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T HazardFunction(T x);

	/// <summary>Evaluates the natural logarithm of the hazard.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T LogHazardFunction(T x) => T.Log(HazardFunction(x));

	/// <summary>Evaluates the accumulated hazard up to the supplied argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T CumulativeHazardFunction(T x) => -LogSurvivalFunction(x);
}