using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

public interface IMomentGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	public T MomentGeneratingFunction(T t);
}