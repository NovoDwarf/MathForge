using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

public interface IProbabilityGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	public T ProbabilityGeneratingFunction(T z);
}