using System.Numerics;

namespace MathForge.Characteristics.Reliability;

public interface IHazardFunction<T> : ISurvivalFunction<T> where T : IFloatingPointIeee754<T>
{
	public T HazardFunction(T x);

	public T LogHazardFunction(T x) => T.Log(HazardFunction(x));

	public T CumulativeHazardFunction(T x) => -LogSurvivalFunction(x);
}