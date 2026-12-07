using System.Numerics;

namespace MathForge.Characteristics.GeneratingFunctions;

public interface ILogMomentGeneratingFunction<T> : IMomentGeneratingFunction<T> where T : IFloatingPointIeee754<T>
{
	public T LogMomentGeneratingFunction(T t);
}