using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

/// <summary>Evaluates the logarithm of the moment-generating function.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ILogMomentGeneratingFunction<T> : IMomentGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the logarithm of the moment generating function at the supplied argument.</summary>
	/// <param name="t">Argument of the generating function.</param>
	public T LogMomentGeneratingFunction(T t);
}