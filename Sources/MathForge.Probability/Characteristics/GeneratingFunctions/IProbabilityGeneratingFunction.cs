using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

/// <summary>Evaluates the expectation of z raised to an integer-valued random variable.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IProbabilityGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the expectation of the argument raised to the random count.</summary>
	public T ProbabilityGeneratingFunction(T z);
}