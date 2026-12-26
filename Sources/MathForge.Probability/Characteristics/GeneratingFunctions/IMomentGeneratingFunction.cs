using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

/// <summary>Evaluates the expectation of exp(tX) where it exists.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IMomentGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the expectation of exp(tX) where it exists.</summary>
	/// <param name="t">Argument of the generating function.</param>
	public T MomentGeneratingFunction(T t);
}