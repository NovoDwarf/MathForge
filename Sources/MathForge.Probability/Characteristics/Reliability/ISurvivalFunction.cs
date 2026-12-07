using System.Numerics;

namespace MathForge.Characteristics.Reliability;

public interface ISurvivalFunction<T> : ISurvivalFunction<T, T> where T : IFloatingPointIeee754<T>;

public interface ISurvivalFunction<TValue, TReal> where TReal : IFloatingPointIeee754<TReal>
{
	public TReal SurvivalFunction(TValue x);

	public TReal LogSurvivalFunction(TValue x) => TReal.Log(SurvivalFunction(x));
}